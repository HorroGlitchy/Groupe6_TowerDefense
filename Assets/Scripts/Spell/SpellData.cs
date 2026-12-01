using System;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    [CreateAssetMenu(fileName = "Spell", menuName = "Scriptable Objects/Spell")]
    public class SpellData : ScriptableObject
    {
        [SerializeField] private float duration;
        [SerializeField] private SpellColliderMapping mapping;
        [SerializeField] private ColliderType collide;
        public float Duration => duration;
    }

}