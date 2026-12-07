using System;
using UnityEngine;

namespace workshopTD
{

    public class FogManager : MonoBehaviour
    {
        [SerializeField] private FogZone[] zones;
        public static FogManager Instance;

        private void Awake()
        {
            Instance = this;
            if (zones == null)
            {
                throw new ArgumentNullException("fogZones cannot be null");
            }
        }

        public static FogZone[] GetZones()
        {
            if (Instance.zones == null)
            {
                return null;
            }
            return Instance.zones;
        }

        public static bool IntersectRay(Ray ray, out FogZone zone)
        {
            bool inter = false;
            zone = null;
            for (int i = 0, l = Instance.zones.Length; i < l; i++)
            {
                zone = Instance.zones[i];
                if (zone.Bounds.IntersectRay(ray))
                {
                    inter = true;
                    break;
                }
            }
            return inter;
        }
    }
}