using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace CozyCleaning.Space
{
    public struct SpawnInstruction
    {
        public ItemData ItemData;
        public Vector3 WorldPosition;
        public Quaternion Rotation;
        public Vector3 Scale;
    }

    public class SpaceGenerator
    {
        private readonly SpaceBiomeSettings _settings;
        private readonly int _chunkSize;
        private readonly float _totalWeight;

        private struct PlacedSphere
        {
            public Vector3 LocalPos;
            public float Radius;
        }

        public SpaceGenerator(SpaceBiomeSettings settings, int chunkSize)
        {
            _settings = settings;
            _chunkSize = chunkSize;
            _totalWeight = settings.GetTotalWeight();
        }

        public List<SpawnInstruction> GenerateInstructions(Vector3Int coord)
        {
            List<SpawnInstruction> instructions = new List<SpawnInstruction>();
            Vector3 chunkWorldPos = new Vector3(coord.x * _chunkSize, coord.y * _chunkSize, coord.z * _chunkSize);
            Vector3 centerPos = chunkWorldPos + Vector3.one * (_chunkSize * 0.5f);

            float rawNoise = noise.snoise((float3)(centerPos * _settings.NoiseScale));
            float noiseValue = (rawNoise + 1f) * 0.5f;

            if (noiseValue < _settings.DensityThreshold) return instructions;

            float normalizedDensity = Mathf.InverseLerp(_settings.DensityThreshold, 1f, noiseValue);
            int targetCount = Mathf.RoundToInt(_settings.DensityCurve.Evaluate(normalizedDensity) * _settings.MaxObjectsPerChunk);

            int seed = coord.x * 73856093 ^ coord.y * 19349663 ^ coord.z * 83492791;
            System.Random prng = new System.Random(seed);
            List<PlacedSphere> placedSpheres = new List<PlacedSphere>();

            for (int i = 0; i < targetCount; i++)
            {
                ItemData item = PickWeightedItem(prng);
                if (item == null || item.Prefab == null) continue;

                float scaleMultiplier = Mathf.Lerp(item.ScaleRange.x, item.ScaleRange.y, (float)prng.NextDouble());
                float finalRadius = item.BaseRadius * scaleMultiplier;
                float padding = Mathf.Min(finalRadius, _chunkSize * 0.4f);

                if (TryFindFreePosition(prng, padding, finalRadius, placedSpheres, out Vector3 localPos))
                {
                    placedSpheres.Add(new PlacedSphere { LocalPos = localPos, Radius = finalRadius });
                    instructions.Add(new SpawnInstruction
                    {
                        ItemData = item,
                        WorldPosition = chunkWorldPos + localPos,
                        Rotation = Quaternion.Euler(
                            (float)prng.NextDouble() * 360f,
                            (float)prng.NextDouble() * 360f,
                            (float)prng.NextDouble() * 360f
                        ),
                        Scale = item.Prefab.transform.localScale * scaleMultiplier
                    });
                }
            }

            return instructions;
        }

        private bool TryFindFreePosition(System.Random prng, float padding, float radius, List<PlacedSphere> existing, out Vector3 result)
        {
            for (int attempt = 0; attempt < _settings.MaxSpawnAttempts; attempt++)
            {
                Vector3 candidate = new Vector3(
                    Mathf.Lerp(padding, _chunkSize - padding, (float)prng.NextDouble()),
                    Mathf.Lerp(padding, _chunkSize - padding, (float)prng.NextDouble()),
                    Mathf.Lerp(padding, _chunkSize - padding, (float)prng.NextDouble())
                );

                bool isValid = true;
                for (int i = 0; i < existing.Count; i++)
                {
                    float minDist = radius + existing[i].Radius + _settings.MinSpacing;
                    if ((candidate - existing[i].LocalPos).sqrMagnitude < minDist * minDist)
                    {
                        isValid = false;
                        break;
                    }
                }

                if (isValid)
                {
                    result = candidate;
                    return true;
                }
            }

            result = Vector3.zero;
            return false;
        }

        private ItemData PickWeightedItem(System.Random prng)
        {
            float roll = (float)prng.NextDouble() * _totalWeight;
            float cumulative = 0f;

            for (int i = 0; i < _settings.itemsToSpawn.Count; i++)
            {
                cumulative += _settings.itemsToSpawn[i].SpawnWeight;
                if (roll <= cumulative) return _settings.itemsToSpawn[i];
            }
            return null;
        }
    }
}
