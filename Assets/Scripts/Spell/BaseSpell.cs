using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    [RequireComponent(typeof(Collider))]
    public class BaseSpell : MonoBehaviour
    {
        private enum SpellType
        {
            LightRay,
            Blizzard,
        }

        [SerializeField] protected SpellData spellData;
        public SpellData SpellData => spellData;

        #region logic
        [SerializeField] private SpellType spellType;
        private List<EnemyScript> enemies;
        #endregion

        #region feedback
        private Material material;
        private const string timeProperty = "_elapsedTime";
        private const string durationProperty = "_Duration";
        private float elapsedTime;
        #endregion


        protected virtual void Awake()
        {
            if (spellData == null)
            {
                throw new System.ArgumentException("Spell data cannot be null");
            }

            Collider collider = GetComponent<Collider>();
            collider.isTrigger = true;
            material = GetComponent<Renderer>().material;
            material.SetFloat(durationProperty, spellData.Duration);
        }


        protected virtual void Start()
        {
            enemies = new List<EnemyScript>();
            gameObject.transform.localScale = spellData.Size;
            elapsedTime = 0f;
            Destroy(gameObject, spellData.Duration);
            SpellAction();
        }


        private void Update()
        {
            elapsedTime += Time.deltaTime;
            AdvanceShader();
        }

        private void OnTriggerEnter(Collider other)
        {

            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyScript enemy = other.gameObject.GetComponent<EnemyScript>();
                if (enemies.Contains(enemy))
                    return;
                enemies.Add(enemy);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyScript enemy = other.gameObject.GetComponent<EnemyScript>();
                if (enemies.Contains(enemy))
                    enemies.Remove(enemy);
            }
        }

        protected virtual void SpellAction()
        {
            Debug.Log("Basic spell: " + gameObject.name);
            switch (spellType)
            {
                case SpellType.FireBall:
                    break;
                case SpellType.LightRay:
                    break;
                case SpellType.Blizzard:
                    break;
            }
        }

        protected virtual float DistributeTicks()
        {
            return spellData.Duration / spellData.Ticks;
        }

        private void AdvanceShader()
        {
            material.SetFloat(timeProperty, elapsedTime);
        }
    }
}