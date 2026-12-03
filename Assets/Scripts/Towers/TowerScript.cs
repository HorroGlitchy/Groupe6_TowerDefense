//Code made by VEROT Loïc

using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using workshopTD;


namespace workshopTD
{
    public class TowerScript : MonoBehaviour
    {

        public enum AttackType
        {
            Solo,
            Zone
        }

        [Header("Tower Options")]
        [SerializeField] private int towerDamage;
        [SerializeField] public int towerCost;
        [SerializeField] private float towerAttackCooldown;
        [SerializeField] private AttackType attackType;
        [SerializeField] private CurrencyManagerScript currencyManager;
        private GameObject soloEnemyCibled;
        private float baseTimer = 0.01f;
        private float timer;

        //List of enemies in the tower's detection range
        [SerializeField] private List<GameObject> enemiesInTowerDetection = new List<GameObject>();

        private void Start()
        {
            currencyManager = GameObject.Find("CurrencyManager").GetComponent<CurrencyManagerScript>();
        }
        void Update()
        {
            if (enemiesInTowerDetection.Count == 0)
            {
                return;
            }

            if (attackType == AttackType.Solo)
            {
                soloEnemyCibled = enemiesInTowerDetection[0];
                timer = timer += Time.deltaTime;

                if (timer >= towerAttackCooldown)
                {
                    AfflictDamage(towerDamage, soloEnemyCibled);
                    timer = baseTimer;
                }
            }
            else if (attackType == AttackType.Zone)
            {
                timer = timer += Time.deltaTime;
                foreach (GameObject enemy in enemiesInTowerDetection)
                {
                    if (timer >= towerAttackCooldown)
                    {
                        AfflictDamage(towerDamage, enemy);
                        timer = baseTimer;
                    }
                }

            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                enemiesInTowerDetection.Add(other.gameObject);
                Debug.Log(other.gameObject.name + " entered the tower's detection range and has been added to the list.");
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.gameObject.CompareTag("Enemy"))
            {
                enemiesInTowerDetection.Remove(other.gameObject);
                Debug.Log(other.gameObject.name + " exited the tower's detection range and has been removed from the list.");
            }
        }

        private void AfflictDamage(int damage, GameObject target)
        {
            if (target == null)
            {
                enemiesInTowerDetection.Remove(target);
                return;
            }

            EnemyScript enemyScript = target.GetComponent<EnemyScript>();

            if (enemyScript == null)
            {
                return;
            }

            enemyScript.TakeDamage(damage, this);
        }

        public void SetDestruction(GameObject target)
        {
            if (target == null)
            {
                return;
            }

            enemiesInTowerDetection.Remove(target);
            Destroy(target);
        }
    }

}
