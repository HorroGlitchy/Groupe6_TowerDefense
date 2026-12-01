using UnityEngine;
using UnityEngine.Serialization;

namespace workshopTD
{

    [CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
    public class SpellData : ScriptableObject
    {
        [SerializeField]
        private float duration;
        public float Duration => duration;
    }

}