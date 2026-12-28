using System.Collections.Generic;
using UnityEngine;

namespace CozyCleaning.Space
{
    [System.Serializable]
    public class ItemData
    {
        public string ItemName;
        public GameObject Prefab;
        public bool IsLoot;
        [Range(0f, 100f)]
        public float SpawnWeight = 10f;
        public Vector2 ScaleRange = new Vector2(0.8f, 1.5f);
        public float BaseRadius = 2f;
    }

    [CreateAssetMenu(menuName = "Custom/Space Biome Settings", fileName = "SpaceBiomeSettings")]
    public class SpaceBiomeSettings : ScriptableObject
    {
        [Header("Настройки 3D Simplex Noise")]
        public float NoiseScale = 0.005f;
        [Range(0f, 1f)]
        public float DensityThreshold = 0.45f;
        public int MaxObjectsPerChunk = 30;
        public AnimationCurve DensityCurve = AnimationCurve.Linear(0, 0, 1, 1);

        [Header("Защита от наложений")]
        public float MinSpacing = 1.5f;
        public int MaxSpawnAttempts = 12;

        [Header("Предметы для спавна")]
        public List<ItemData> itemsToSpawn;

        public float GetTotalWeight()
        {
            float total = 0f;
            foreach (var item in itemsToSpawn) total += item.SpawnWeight;
            return total;
        }
    }
}