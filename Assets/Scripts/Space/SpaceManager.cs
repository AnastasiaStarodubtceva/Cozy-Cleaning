using System.Collections.Generic;
using UnityEngine;

namespace CozyCleaning.Space
{
    public class SpaceManager : MonoBehaviour
    {
        [Header("Зависимости")]
        [SerializeField] private Transform _ship;
        [SerializeField] private SpaceBiomeSettings _settings;

        [Header("Сетка мира")]
        [SerializeField] private int _chunkSize = 100;
        [SerializeField] private int _viewDistance = 2;

        private SpaceObjectPool _objectPool;
        private SpaceGenerator _generator;

        private struct ActiveObjectRecord
        {
            public GameObject Prefab;
            public GameObject Instance;
        }

        private readonly Dictionary<Vector3Int, List<ActiveObjectRecord>> _activeChunks = new Dictionary<Vector3Int, List<ActiveObjectRecord>>();
        private Vector3Int _currentPlayerChunk;

        void Awake()
        {
            _objectPool = GetComponent<SpaceObjectPool>();
            _generator = new SpaceGenerator(_settings, _chunkSize);
        }

        void Start() => UpdateChunks(true);
        void Update() => UpdateChunks(false);

        private void UpdateChunks(bool force)
        {
            if (_ship == null || _settings == null) return;

            Vector3Int newPlayerChunk = new Vector3Int(
                Mathf.FloorToInt(_ship.position.x / _chunkSize),
                Mathf.FloorToInt(_ship.position.y / _chunkSize),
                Mathf.FloorToInt(_ship.position.z / _chunkSize)
            );

            if (newPlayerChunk == _currentPlayerChunk && !force) return;
            _currentPlayerChunk = newPlayerChunk;

            HashSet<Vector3Int> neededChunks = new HashSet<Vector3Int>();

            for (int x = -_viewDistance; x <= _viewDistance; x++)
            {
                for (int y = -_viewDistance; y <= _viewDistance; y++)
                {
                    for (int z = -_viewDistance; z <= _viewDistance; z++)
                    {
                        Vector3Int coord = _currentPlayerChunk + new Vector3Int(x, y, z);
                        neededChunks.Add(coord);

                        if (!_activeChunks.ContainsKey(coord))
                        {
                            LoadChunk(coord);
                        }
                    }
                }
            }

            List<Vector3Int> chunksToUnload = new List<Vector3Int>();
            foreach (var kvp in _activeChunks)
            {
                if (!neededChunks.Contains(kvp.Key))
                {
                    UnloadChunk(kvp.Value);
                    chunksToUnload.Add(kvp.Key);
                }
            }

            foreach (var coord in chunksToUnload) _activeChunks.Remove(coord);
        }

        private void LoadChunk(Vector3Int coord)
        {
            List<SpawnInstruction> instructions = _generator.GenerateInstructions(coord);
            List<ActiveObjectRecord> spawnedRecords = new List<ActiveObjectRecord>(instructions.Count);

            for (int i = 0; i < instructions.Count; i++)
            {
                var inst = instructions[i];
                GameObject obj = _objectPool.Get(inst.ItemData.Prefab, inst.WorldPosition, inst.Rotation, inst.Scale);
                spawnedRecords.Add(new ActiveObjectRecord { Prefab = inst.ItemData.Prefab, Instance = obj });
            }

            _activeChunks.Add(coord, spawnedRecords);
        }

        private void UnloadChunk(List<ActiveObjectRecord> records)
        {
            for (int i = 0; i < records.Count; i++)
            {
                _objectPool.Return(records[i].Prefab, records[i].Instance);
            }
        }
    }
}
