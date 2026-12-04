using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{

    public class FogManager : MonoBehaviour
    {
        [Serializable]
        private struct FogArray<T> : IEnumerable<T> where T : UnityEngine.Object
        {
            private T[,] _items;

            public readonly int Length => _items.Length;

            public FogArray(int depth, int size)
            {
                if (depth <= 0 || size <= 0)
                {
                    throw new ArgumentException();
                }
                _items = new T[depth, size];
            }

            public T this[int d, int i]
            {
                get => _items[d, i];
                set => _items[d, i] = value;
            }

            private void ValidateIndex(int d, int i)
            {
                //if (_items.)
            }

            public IEnumerator<T> GetEnumerator()
            {
                throw new NotImplementedException();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }

        [SerializeField] FogArray<GameObject> fogs;
    }
}