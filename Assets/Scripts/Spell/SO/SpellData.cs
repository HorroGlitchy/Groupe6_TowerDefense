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
        [Header("Properties")]
        [SerializeField] private float duration;
        [SerializeField] private float sizeX = 1f;
        [SerializeField] private float sizeZ = 1f;
        [SerializeField] private SpellShape type = SpellShape.Circle;
        public UnityEvent validation;
        public float Duration => duration;
        public Vector3 Size => Vector3.up + (Vector3.right * sizeX) + (Vector3.forward * sizeZ);
        public SpellShape Type => type;

        private void OnValidate()
        {
            validation.Invoke();
        }


    }
}