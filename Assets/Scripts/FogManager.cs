using System;
using System.Collections;
using UnityEngine;

namespace workshopTD
{

    public class FogManager : MonoBehaviour
    {
        [Serializable]
        private struct FogArray<GameObject> : IEnumerable
        {
            private GameObject[,] _items;

            public readonly int Length => _items.Length;

            public FogArray(int depth, int size)
            {
                if (depth <= 0 || size <= 0)
                {
                    throw new ArgumentException();
                }
                _items = new GameObject[depth, size];
            }

            public GameObject this[int d, int i]
            {
                get => _items[d, i];
                set => _items[d, i] = value;
            }

            private void ValidateIndex(int d, int i)
            {
                //if (_items.)
            }

            public IEnumerator GetEnumerator()
            {
                throw new NotImplementedException();
            }
        }

        [SerializeField] FogArray<GameObject> fogs;
    }
}