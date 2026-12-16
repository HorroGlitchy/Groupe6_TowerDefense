using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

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
        [SerializeField] protected VisualEffect effect;
        [SerializeField] protected float effectDelay;
        [SerializeField] protected Vector3 effectScale = Vector3.one;

        protected static GameObject SpellVFXFolderObject;
        public SpellData SpellData => spellData;

        #region logic
        private SpellStatus status;
        protected List<EnemyScript> enemies;
        private WaitForSeconds delayWFS;
        #endregion

        protected virtual void Awake()
        {
            if (SpellVFXFolderObject == null)
            {
                SpellVFXFolderObject = new GameObject("SpellVFXObject");
            }

            if (spellData == null)
            {
                throw new ArgumentException("Spell data cannot be null");
            }

            Collider collider = GetComponent<Collider>();
            collider.isTrigger = true;
            delayWFS = new WaitForSeconds(spellData.CastDelay);
            status = SpellStatus.Casting;
        }


        protected virtual void Start()
        {
            enemies = new List<EnemyScript>();
            gameObject.transform.localScale = spellData.Size;
            StartCoroutine(WaitDelayCR());
            if (SpellData.Type != SpellType.ThunderStorm)
            {
                StartCoroutine(VFXDelay());
                effect.transform.SetParent(SpellVFXFolderObject.transform, true);
                effect.transform.localScale = effectScale;
            }
            Renderer magicCircleRender = GetComponentInChildren<Renderer>();
            if (magicCircleRender != null)
            {
                magicCircleRender.material.SetColor("_Color", spellData.Color);
            }
        }

        private void OnTriggerEnter(Collider other)
        {

            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyScript enemy = other.gameObject.GetComponent<EnemyScript>();
                if (enemies.Contains(enemy))
                    return;

                enemies.Add(enemy);
                enemy.onDeath.AddListener(EnemyDied);

                if (enemy.IsInFog)
                    return;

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
            if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
            {
                EnemyScript enemy = other.gameObject.GetComponent<EnemyScript>();
                if (enemies.Contains(enemy))
                {
                    enemies.Remove(enemy);
                    if (spellData.Type == SpellType.Blizzard)
                    {
                        enemy.NormalSpeed();
                    }
                }
            }
        }

        private void EnemyDied(GameObject obj)
        {
            EnemyScript enemy = obj.GetComponent<EnemyScript>();
            enemies.Remove(enemy);
        }

        protected EnemyScript GetStrongest()
        {
            int highest = 0;
            EnemyScript enemy = null;
            if (enemies.Count > 0)
            {
                for (int i = 0, l = enemies.Count; i < l; i++)
                {
                    EnemyScript temp = enemies[i];
                    if (temp.IsInFog)
                    {
                        continue;
                    }
                    if (temp.Life > highest)
                    {
                        highest = temp.Life;
                        enemy = temp;
                    }
                }
            }

            return enemy;
        }

        private IEnumerator WaitDelayCR()
        {
            yield return delayWFS;
            Destroy(gameObject, spellData.Duration);
            SpellAction();
        }

        private IEnumerator VFXDelay()
        {
            yield return new WaitForSeconds(effectDelay);
            effect.gameObject.SetActive(true);
        }

        protected virtual void SpellAction()
        {
            status = SpellStatus.Activated;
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
        private void DamageEnemies()
        {
            List<EnemyScript> temp = new List<EnemyScript>(enemies);

            foreach (EnemyScript enemy in temp)
            {
                if (enemy.IsInFog)
                    continue;

                enemy.TakeDamage(spellData.Damage);
            }
        }
        private void DamageEnemy(EnemyScript enemy)
        {
            enemy.TakeDamage(spellData.Damage);
        }

        private void BlizzardEnemies()
        {
            float slow = 1 - (spellData.SlowEfficiency / 100);
            List<EnemyScript> temp = new List<EnemyScript>(enemies);
            foreach (EnemyScript enemy in temp)
            {
                if (enemy.IsInFog)
                    continue;
                enemy.SlowDown(slow);
            }
            Debug.Log("Blizzard cast");
        }

        private void BlizzardEnemy(EnemyScript enemy)
        {
            float slow = 1 - (spellData.SlowEfficiency / 100);
            enemy.SlowDown(slow);
        }

        private void OnDestroy()
        {
            if (spellData.Type == SpellType.Blizzard)
            {
                foreach (EnemyScript enemy in enemies)
                {
                    enemy.NormalSpeed();
                }
            }
        }
    }
}