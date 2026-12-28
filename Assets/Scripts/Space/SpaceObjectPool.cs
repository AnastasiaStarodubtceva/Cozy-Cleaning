using System.Collections.Generic;
using UnityEngine;

namespace CozyCleaning.Space
{
    public class SpaceObjectPool : MonoBehaviour
    {
        private readonly Dictionary<GameObject, Stack<GameObject>> _objectPool = new Dictionary<GameObject, Stack<GameObject>>();

        public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (!_objectPool.ContainsKey(prefab))
            {
                _objectPool[prefab] = new Stack<GameObject>();
            }

            GameObject obj;
            if (_objectPool[prefab].Count > 0)
            {
                obj = _objectPool[prefab].Pop();
                obj.transform.SetPositionAndRotation(position, rotation);
                obj.transform.localScale = scale;
                obj.SetActive(true);
            }
            else
            {
                obj = Instantiate(prefab, position, rotation, transform);
                obj.transform.localScale = scale;
            }

            return obj;
        }

        public void Return(GameObject prefab, GameObject instance)
        {
            if (instance == null) return;

            instance.SetActive(false);
            if (!_objectPool.ContainsKey(prefab))
            {
                _objectPool[prefab] = new Stack<GameObject>();
            }
            _objectPool[prefab].Push(instance);
        }
    }
}
