using UnityEngine;
using UnityEngine.Events;

namespace workshopTD
{
    public enum SpellShape
    {
        Circle,
        Box
    }
    [CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell"), ExecuteAlways]
    public class SpellData : ScriptableObject
    {
        [Header("Shape")]
        [SerializeField] private float sizeX = 1f;
        [SerializeField] private float sizeZ = 1f;
        [SerializeField] private float castDelay = 1f;
        [SerializeField] private SpellShape shape = SpellShape.Circle;

        [Header("Tick (Ignore if not tick spell)")]
        [SerializeField] private int ticks;
        [SerializeField] private float duration;
        public UnityEvent validation;

        public Vector3 Size => Vector3.up + (Vector3.right * sizeX) + (Vector3.forward * sizeZ);
        public float CastDelay => castDelay;
        public SpellShape Shape => shape;
        public int Ticks => ticks;
        public float TickDelay => duration / ticks;
        public float Duration => duration;
        private void OnValidate()
        {
            validation.Invoke();
        }


    }
}