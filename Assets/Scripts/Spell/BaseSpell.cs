using System;
using UnityEngine;

namespace workshopTD
{
    [Serializable, RequireComponent(typeof(Collider))]
    public class BaseSpell : MonoBehaviour
    {
        [SerializeField] private SpellData spellData;
        internal SpellData SpellData { set => spellData = value; }

        #region logic
        private Collider collider;
        #endregion

        #region feedback
        private Material material;
        private const string timeProperty = "_elapsedTime";
        private const string durationProperty = "_Duration";
        private float _elapsedTime;
        #endregion

        private void Awake()
        {
            if (spellData == null)
            {
                throw new System.ArgumentException("Spell data cannot be null");
            }

            collider = GetComponent<Collider>();
            material = GetComponent<Renderer>().material;
            material.SetFloat(durationProperty, spellData.Duration);
        }

        private void Start()
        {
            gameObject.transform.localScale = spellData.Size * Vector3.one;
            _elapsedTime = 0f;
            Destroy(gameObject, spellData.Duration);

        }

        private void Update()
        {
            _elapsedTime += Time.deltaTime;
            AdvanceShader();
        }

        private void AdvanceShader()
        {
            material.SetFloat(timeProperty, _elapsedTime);
        }
    }
}