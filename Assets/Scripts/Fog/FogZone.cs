using NUnit.Framework;
using System;
using Unity.VisualScripting;
using UnityEngine;

namespace workshopTD
{
    public class FogZone : MonoBehaviour
    {
        private class FogStatus
        {
            public FogStatus(Transform transform) { active = true; this.transform = transform; }
            public bool active;
            private Transform transform;
            public Transform Transform => transform;
        }

        private FogStatus[] childs;

        private void Start()
        {
            childs = new FogStatus[transform.childCount];
            for (int i = 0, l = transform.childCount; i < l; i++)
            {
                Transform child = transform.GetChild(i);
                Debug.Log($"{child.name}");
                childs[i] = new FogStatus(child);
            }
        }

        public void LiftFogArea()
        {
            if (TryGetFirstActive(out FogStatus status))
            {
                status.active = false;
                status.Transform.gameObject.SetActive(false);
            }
        }
        private bool TryGetFirstActive(out FogStatus first)
        {
            for (int i = 0, l = childs.Length; i < l; i++)
            {
                if (childs[i].active)
                {
                    first = childs[i];
                    return true;
                }
            }
            first = null;
            return false;
        }
    }
}