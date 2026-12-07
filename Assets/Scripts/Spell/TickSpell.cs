using System;
using System.Collections;
using UnityEngine;

namespace workshopTD
{


    public class TickSpell : BaseSpell
    {

        #region tick
        private int tickCount;
        private WaitForSeconds tickDelay;
        #endregion
        protected override void Awake()
        {
            base.Awake();
            tickDelay = new WaitForSeconds(spellData.TickDelay);
        }
        protected override void Start()
        {
            tickCount = 0;
            base.Start();
        }
        protected override void SpellAction()
        {
            base.SpellAction();
            StartCoroutine(SpellCR());
        }
        protected virtual IEnumerator SpellCR()
        {
            do
            {
                tickCount++;
                TickAction();
                yield return tickDelay;
            } while (tickCount < spellData.Ticks);
        }
        private void TickAction()
        {
            switch (spellData.Type)
            {
                case SpellType.FireBall:
                    FireBallTick();
                    break;
                case SpellType.ThunderStorm:
                    ThunderStormTick();
                    break;
            }
        }

        private void FireBallTick()
        {
            foreach (EnemyScript enemy in enemies)
            {
                if (enemy.IsInFog)
                    continue;
                enemy.TakeDamage(spellData.TickDamage);
            }
        }
        private void ThunderStormTick()
        {
            EnemyScript target = GetStrongest();
            if (target != null)
            {
                target.TakeDamage(spellData.Damage);
            }
        }
    }
}
