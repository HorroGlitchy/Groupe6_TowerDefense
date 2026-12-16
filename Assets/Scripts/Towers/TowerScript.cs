//Code made by VEROT Loïc

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.VFX;


namespace workshopTD
{
    public class TowerScript : MonoBehaviour
    {
        public enum AttackType
        {
            Solo,
            Zone
        }

        public enum EnemyTarget
        {
            Ground,
            Air,
            Both
        }

        public enum TypeCost
        {
            Gold,
            Mana
        }

        [Header("Tower Options")]
        [SerializeField] private int towerDamage;
        [SerializeField] private float towerAttackCooldown;
        [SerializeField] private AttackType attackType;
        [SerializeField] private EnemyTarget enemyTarget;

        //List of enemies in the tower's detection range
        [SerializeField] private List<GameObject> enemiesInTowerDetection = new List<GameObject>();

        [Header("Currency Options")]
        [SerializeField] private CurrencyManagerScript currencyManager;
        [SerializeField] private TypeCost typeCost;
        [SerializeField] public int towerGoldCost;
        [SerializeField] public int fireRuneCost;
        [SerializeField] public int iceRuneCost;
        [SerializeField] public int thunderRuneCost;
        [SerializeField] private int shootCost;
        [SerializeField] private int maxAmmo;
        [SerializeField] private int ammoRefillAmount;

        [Header("Tower Options")]
        [SerializeField] private bool slowsEnemies = false;
        [SerializeField] private float speedFreeze = 0.75f;

        private int currentAmmo;

        [Header("Tower UI")]
        [SerializeField] private Slider manaBar;
        private float currentAmmoToMaxRatio;

        private GameObject soloEnemyCibled;
        private float baseTimer = 0.01f;
        private float timer;

        public TowerCost cost;
        [SerializeField] Renderer[] thunderRenderers;


        [Header("Projectile"), Space(10f)]
        [SerializeField] private bool hasProjectile = false;
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private float flightTime = 1f;
        [SerializeField] private AnimationCurve y_Curve = new(new Keyframe(0f, 0f), new Keyframe(0.5f, 1f), new Keyframe(1f, 0f));
        [SerializeField] private float y_Height = 3f;
        [SerializeField] private Transform origPos;
        private bool projIsShot = false;
        private bool skipProj = false;
        private Transform targetTForm;
        private GameObject proj;

        [Header("Gizmos")]
        [SerializeField, Range(10f, 100f)] private int lineSegments = 10;
        [SerializeField] private Transform debugPos;

        private void Start()
        {
            currentAmmo = maxAmmo;
            RefreshManaBar();
            currencyManager = GameObject.Find("CurrencyManager").GetComponent<CurrencyManagerScript>();
        }
        void Update()
        {
            if (enemiesInTowerDetection.Count == 0)
            {
                return;
            }

            timer = timer += Time.deltaTime;
            if (attackType == AttackType.Solo && currentAmmo >= shootCost)
            {
                soloEnemyCibled = GetFirstVisibleEnemy();
                if (soloEnemyCibled == null)
                {
                    return;
                }

                if (timer >= towerAttackCooldown)
                {
                    if (hasProjectile)
                    {
                        StartCoroutine(ShootProj());
                    }
                    else
                    {
                        DrainAmmo(shootCost);
                        AfflictDamage(towerDamage, soloEnemyCibled);
                        timer = baseTimer;
                        targetTForm = soloEnemyCibled.transform;
                    }
                }
            }
            else if (attackType == AttackType.Zone)
            {
                if (currentAmmo >= shootCost)
                {

                    if (timer >= towerAttackCooldown)
                    {
                        timer = baseTimer;
                        foreach (GameObject enemy in enemiesInTowerDetection)
                        {
                            AfflictDamage(towerDamage, enemy);
                        }
                        DrainAmmo(shootCost);
                    }
                }
                else if (slowsEnemies)
                {
                    foreach (GameObject enemy in enemiesInTowerDetection)
                    {
                        EnemyScript es = enemy.GetComponent<EnemyScript>();
                        es.NormalSpeed();
                    }
                }
            }
        }


        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                Debug.Log("enemy entered");
                if (CheckIfRight(other))
                {
                    enemiesInTowerDetection.Add(other.gameObject);
                    other.GetComponent<EnemyScript>().onDeath.AddListener(EnemyDeath);
                }

                if (currentAmmo > shootCost)
                {
                    if (slowsEnemies && other.TryGetComponent<EnemyScript>(out EnemyScript es))
                        es.SlowDown(speedFreeze);
                }
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                enemiesInTowerDetection.Remove(other.gameObject);

                if (slowsEnemies && other.TryGetComponent<EnemyScript>(out EnemyScript es))
                    es.NormalSpeed();
            }
        }

        private void AfflictDamage(int damage, GameObject target)
        {
            if (target == null)
            {
                return;
            }

            EnemyScript enemyScript = target.GetComponent<EnemyScript>();

            if (enemyScript == null)
            {
                return;
            }

            enemyScript.TakeDamage(damage);
        }
        private void EnemyDeath(GameObject enemy)
        {
            enemiesInTowerDetection.Remove(enemy);
            StopCoroutine(ShootProj());
        }

        private bool CheckIfRight(Collider other)
        {
            if (other.gameObject.TryGetComponent<EnemyScript>(out EnemyScript enemy))
            {
                if (enemy.enemyType.ToString() == enemyTarget.ToString())
                {
                    return true;
                }
                else if (enemyTarget.ToString() == "Both")
                {
                    return true;
                }
            }
            return false;
        }

        private GameObject GetFirstVisibleEnemy()
        {
            GameObject enemyVal = null;
            for (int i = 0, l = enemiesInTowerDetection.Count; i < l; i++)
            {
                GameObject e = enemiesInTowerDetection[i];
                if (e.TryGetComponent<EnemyScript>(out EnemyScript enemy))
                {
                    if (!enemy.IsInFog && !enemy.FatedToDie)
                    {
                        enemyVal = e;
                        break;
                    }
                }
            }
            return enemyVal;
        }

        public void DrainAmmo(int value)
        {
            Debug.Log("draining ammo " + value);
            currentAmmo -= value;
            RefreshManaBar();
            if (currentAmmo < shootCost)
            {
                ToggleTowerManaFeedback(hasMana: false);
            }
        }


        public void AddAmmo()
        {

            int refill = Mathf.Min(BaseFountainScript.Instance.manaStock, ammoRefillAmount);
            BaseFountainScript.Instance.manaStock -= refill;
            print(refill + " refill ammo");
            currentAmmo += refill;
            if (currentAmmo >= maxAmmo)
            {
                currentAmmo = maxAmmo;
            }
            RefreshManaBar();
            BaseFountainScript.Instance.UpdateManaBar();

            ToggleTowerManaFeedback(hasMana: true);
        }
        private void ToggleTowerManaFeedback(bool hasMana)
        {
            void ToggleIce()
            {
                VisualEffect effect = GetComponentInChildren<VisualEffect>();
                GameObject sol = transform.Find("SolRond").gameObject;
                effect.enabled = hasMana;
                sol.SetActive(hasMana);
            }
            void ToggleThunder()
            {
                if (thunderRenderers.Length > 0)
                {
                    for (int i = 0, l = thunderRenderers.Length; i < l; i++)
                    {
                        thunderRenderers[i].material.SetInt("_UseRimLight", hasMana ? 1 : 0);
                    }
                }
            }
            void ToggleFire()
            {
                VisualEffect effect = GetComponent<VisualEffect>();
                effect.enabled = hasMana;
            }

            if (slowsEnemies)
            {
                ToggleIce();
            }
            else if (enemyTarget == EnemyTarget.Air)
            {
                ToggleThunder();
            }
            else
            {
                ToggleFire();
            }

        }

        private void RefreshManaBar()
        {

            currentAmmoToMaxRatio = (float)currentAmmo / (float)maxAmmo;
            manaBar.value = currentAmmoToMaxRatio;
        }

        #region projectile
        private IEnumerator ShootProj()
        {
            if (!projIsShot)
            {
                targetTForm = soloEnemyCibled.transform;
                AddFateDamage(targetTForm.gameObject);
                projIsShot = true;
                DrainAmmo(shootCost);
                timer = baseTimer;

                proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                float currentTime = 0;
                while (currentTime < flightTime)
                {
                    currentTime += Time.deltaTime;

                    if (targetTForm == null)
                    {
                        break;
                    }
                    Vector3 targetPos = targetTForm.position;
                    float t = Mathf.Clamp01(currentTime / flightTime);
                    Vector3 nextPos = Evaluate(t, targetPos);

                    proj.transform.position = nextPos;
                    yield return null;
                }

                if (targetTForm != null)
                {
                    proj.transform.position = targetTForm.position;
                    RemoveFateDamage(targetTForm.gameObject);
                    AfflictDamage(towerDamage, targetTForm.gameObject);
                }

                Destroy(proj);
                projIsShot = false;
            }
        }

        private Vector3 Evaluate(float t, Vector3 targetPos)
        {

            Vector3 linear = Vector3.Lerp(origPos.position, targetPos, t);
            float y = y_Curve.Evaluate(t) * y_Height;
            return linear + Vector3.up * y;
        }

        private void AddFateDamage(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            EnemyScript enemy = target.GetComponent<EnemyScript>();
            if (enemy == null)
            {
                return;
            }
            enemy.AddFatedDamage(towerDamage);
        }

        private void RemoveFateDamage(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            EnemyScript enemy = target.GetComponent<EnemyScript>();
            if (enemy == null)
            {
                return;
            }
            enemy.RemoveFatedDamage(towerDamage);
        }

        public void SkipProj()
        {
            if (!projIsShot)
                return;
            Destroy(proj);
            RemoveFateDamage(targetTForm.gameObject);
            AfflictDamage(towerDamage, targetTForm.gameObject);

        }


        private void OnDrawGizmos()
        {
            if (hasProjectile && origPos != null)
            {
                if (debugPos != null)
                {
                    targetTForm = debugPos;
                }
                if (targetTForm == null)
                    return;
                Gizmos.color = Color.indianRed;
                Vector3 currentPos = Evaluate(0f, targetTForm.position);
                for (int i = 1; i < lineSegments; i++)
                {
                    float t = i / (float)(lineSegments - 1);
                    Vector3 nextPos = Evaluate(t, targetTForm.position);
                    Gizmos.DrawLine(currentPos, nextPos);
                    currentPos = nextPos;
                }
            }
        }
        #endregion
    }

}
