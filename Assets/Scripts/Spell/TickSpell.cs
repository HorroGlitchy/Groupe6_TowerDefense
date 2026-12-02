using System;
using System.Collections;
using UnityEngine;

namespace workshopTD
{


    public class TickSpell : BaseSpell
    {
        private enum SpellType
        {
            FireBall,
            ThunderStorm,
        }

        [SerializeField] private SpellType spellType;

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
            switch (spellType)
            {
                case SpellType.ThunderStorm:

                    break;
            }
            Debug.Log($"Tick spell: {transform.name}, count : {tickCount}");
        }

    }
}
