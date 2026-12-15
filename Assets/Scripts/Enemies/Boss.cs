using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    public enum DamageType
    {
        Wind,
        Fire,
        Ice,
        Thunder
    }
    public static class ListShuffle
    {
        private static System.Random rng = new System.Random();
        public static IList<T> Shuffle<T>(this IList<T> list)
        {
            int n = list.Count;
            List<T> tempList = list as List<T>;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                T value = tempList[k];
                tempList[k] = list[n];
                tempList[n] = value;
            }
            return tempList;
        }

    }

    public class Boss : EnemyScript
    {
        [Header("Boss Phase")]
        [SerializeField] private int phase1Threshold;
        [SerializeField] private int phase2Threshold;
        [SerializeField, Range(0f, 1f)] private float shieldStrength;
        private DamageType shieldType;

        [Header("Attack")]
        [SerializeField] private float attackRange;
        [SerializeField] private int drainAmount;
        [SerializeField, Min(1f)] private int maxTargetCount;
        [SerializeField, Min(0f)] private float drainCooldown;
        private float currentWait;

        private List<TowerScript> towersInRange;

        protected override void Start()
        {
            base.Start();
            towersInRange = new List<TowerScript>();
        }

        private void Update()
        {
            currentWait += Time.deltaTime;
            if (currentWait >= drainCooldown)
            {
                towersInRange.Clear();
                Collider[] overlaps = Physics.OverlapSphere(transform.position, attackRange);
                foreach (Collider item in overlaps)
                {
                    if (item.TryGetComponent<TowerScript>(out TowerScript tower))
                    {
                        if (towersInRange.Contains(tower))
                            continue;
                        towersInRange.Add(tower);
                    }
                }
                DrainTowers();
                currentWait = 0f;
            }
        }

        #region takeDamage
        public void TakeDamage(int damage, DamageType type)
        {
            if (type == shieldType)
            {
                damage = (int)(damage * 1f - shieldStrength);
            }
            TakeDamage(damage);
        }

        new private void TakeDamage(int damage)
        {
            base.TakeDamage(damage);
        }
        #endregion

        #region towerDrain
        private void DrainTowers()
        {
            if (towersInRange.Count == 1)
            {
                towersInRange[0].DrainAmmo(drainAmount);
            }
            else
            {
                List<TowerScript> temp = towersInRange.Shuffle<TowerScript>() as List<TowerScript>;
                for (int i = 0; i < maxTargetCount; i++)
                {
                    if (i >= temp.Count)
                        break;

                    temp[i].DrainAmmo(drainAmount);
                }
            }
        }
        #endregion

        private void OnDrawGizmos()
        {
            if (attackRange <= 0f)
                return;

            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}