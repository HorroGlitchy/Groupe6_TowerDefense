using UnityEngine;

namespace workshopTD
{
    [CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
    public class SpellData : ScriptableObject
    {
        [Header("Properties")]
        [SerializeField] private float duration;
        [SerializeField] private float size = 1f;
        public float Duration => duration;
        public float Size => size;


    }
}