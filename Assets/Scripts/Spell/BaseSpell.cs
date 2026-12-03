using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    [RequireComponent(typeof(Collider))]
    public class BaseSpell : MonoBehaviour
    {
        private enum SpellStatus
        {
            Casting,
            Activated
        }
        [SerializeField] protected SpellData spellData;
        public SpellData SpellData => spellData;

        #region logic
        private SpellStatus status;
        protected List<EnemyScript> enemies;
        private WaitForSeconds delayWFS;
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
            GetComponent<Renderer>().enabled = false;
            delayWFS = new WaitForSeconds(spellData.CastDelay);
            status = SpellStatus.Casting;
        }


        protected virtual void Start()
        {
            enemies = new List<EnemyScript>();
            gameObject.transform.localScale = spellData.Size;
            elapsedTime = 0f;
            StartCoroutine(WaitDelayCR());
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

                if (status == SpellStatus.Activated)
                {
                    switch (spellData.Type)
                    {
                        case SpellType.FireBall:
                        case SpellType.LightRay:
                            DamageEnemy(enemy);
                            break;
                        case SpellType.Blizzard:
                            BlizzardEnemy(enemy);
                            break;
                    }
                }
            }
        }


        private void OnTriggerExit(Collider other)
        {
            if (status == SpellStatus.Activated)
                return;

            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyScript enemy = other.gameObject.GetComponent<EnemyScript>();
                if (enemies.Contains(enemy))
                    enemies.Remove(enemy);
            }
        }

        private IEnumerator WaitDelayCR()
        {
            yield return delayWFS;
            elapsedTime = 0;
            material.SetFloat(durationProperty, spellData.Duration);
            GetComponent<Renderer>().enabled = true;
            Destroy(gameObject, spellData.Duration);
            SpellAction();
        }

        protected virtual void SpellAction()
        {
            status = SpellStatus.Activated;
            Debug.Log("Basic spell: " + gameObject.name);
            switch (spellData.Type)
            {
                case SpellType.FireBall:
                case SpellType.LightRay:
                    DamageEnemies();
                    break;
                case SpellType.Blizzard:
                    BlizzardEnemies();
                    break;
            }
        }

        protected virtual float DistributeTicks()
        {
            return spellData.Duration / spellData.Ticks;
        }

        private void DamageEnemies()
        {
            foreach (EnemyScript enemy in enemies)
            {
                enemy.TakeDamage(spellData.Damage);
            }
        }
        private void DamageEnemy(EnemyScript enemy)
        {
            enemy.TakeDamage(spellData.Damage);
        }

        private void BlizzardEnemies()
        {
            foreach (EnemyScript enemy in enemies)
            {
                //slow logic
            }
            Debug.Log("Blizzard cast");
        }

        private void BlizzardEnemy(EnemyScript enemy)
        {
            //slow logic
            Debug.Log($"{enemy.gameObject.name} entered blizzard");
        }
        private void AdvanceShader()
        {
            material.SetFloat(timeProperty, elapsedTime);
        }
    }
}