using System;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    public enum ColliderType
    {
        square,
        circle
    }

    [CreateAssetMenu(fileName = "SpellCollidersMapping", menuName = "Scriptable Objects/Spell Collider Mapping")]
    public class SpellColliderMapping : ScriptableObject
    {
        [Serializable]
        public struct ColliderMapping
        {
            public ColliderType type;
            public GameObject prefab;
        }

        [SerializeField] private GameObject fallbackObject;
        [SerializeField] private List<ColliderMapping> map = new();
        private Dictionary<ColliderType, GameObject> dict;

        private void OnEnable()
        {
            MakeDict();
        }

        private void MakeDict()
        {
            dict = new();
            if (map == null) return;
            foreach (var item in map)
            {
                if (item.prefab != null)
                {
                    dict[item.type] = item.prefab;
                }
            }
        }

        public GameObject GetType(ColliderType type)
        {
            if (dict == null)
            {
                MakeDict();
            }

            if (dict.TryGetValue(type, out GameObject prefab))
            {
                return prefab;
            }

            return fallbackObject;
        }
    }
}