using UnityEngine;
using UnityEngine.Events;

namespace workshopTD
{
    public enum SpellShape
    {
        Circle,
        Box
    }

    public enum SpellType
    {
        FireBall,
        ThunderStorm,
        Blizzard,
        [InspectorName("Ray of Light")]
        LightRay,
    }

    [CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell"), ExecuteAlways]
    public class SpellData : ScriptableObject
    {
        [Header("Shape")]
        [SerializeField] private float sizeX = 1f;
        [SerializeField] private float sizeZ = 1f;
        [SerializeField] private SpellShape shape = SpellShape.Circle;

        [Header("Spell Data")]
        [SerializeField] private SpellType type;
        [SerializeField] private float castDelay = 1f;
        [SerializeField] private int damage = 1;
        [SerializeField] private float slowEfficiency = 0;

        [Header("Tick (Ignore if not tick spell)")]
        [SerializeField] private int ticks;
        [SerializeField] private float duration;
        [SerializeField] private int tickDamage = 1;

        [SerializeField] private Color spellColor;


        public UnityEvent validation;

        public Vector3 Size => Vector3.up + (Vector3.right * sizeX) + (Vector3.forward * sizeZ);
        public SpellShape Shape => shape;
        public SpellType Type => type;
        public float CastDelay => castDelay;
        public int Damage => damage;
        public float SlowEfficiency => slowEfficiency;
        public int Ticks => ticks;
        public float TickDelay => duration / ticks;
        public int TickDamage => tickDamage;
        public float Duration => duration;
        public Color Color => spellColor;
        private void OnValidate()
        {
            validation.Invoke();
        }


    }
}