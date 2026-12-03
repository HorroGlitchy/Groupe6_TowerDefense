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
            float tickTime = DistributeTicks();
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
                enemy.TakeDamage(spellData.TickDamage);
            }
            Debug.Log($"FireBall Tick: {tickCount}");
        }
        private void ThunderStormTick()
        {
            Debug.Log($"ThunderStorm Tick: {tickCount}");
        }
    }
}
