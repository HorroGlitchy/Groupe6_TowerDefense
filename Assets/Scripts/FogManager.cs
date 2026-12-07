using System;
using UnityEngine;

namespace workshopTD
{

    public class FogManager : MonoBehaviour
    {
        [SerializeField] private FogZone[] zones;

        private void Awake()
        {
            if (zones == null)
            {
                throw new ArgumentNullException("fogZones cannot be null");
            }
        }

        private void Start()
        {
            
        }

        public void FindObject(GameObject go)
        {
            //
        }


    }
}