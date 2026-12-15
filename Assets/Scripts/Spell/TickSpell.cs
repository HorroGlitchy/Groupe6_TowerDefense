using System;
using System.Collections;
using UnityEngine;

namespace workshopTD
{


    public class TickSpell : BaseSpell
    {

        #region tick
        private int tickCount;
        private WaitForSeconds visualDelay;
        private WaitForSeconds tickDelay;
        private EnemyScript target;
        #endregion

        #region vfx
        private float offsetY;
        #endregion
        protected override void Awake()
        {
            base.Awake();
            visualDelay = new WaitForSeconds(spellData.TickDelay - effectDelay);
            tickDelay = new WaitForSeconds(effectDelay);
        }
        protected override void Start()
        {
            tickCount = 0;
            base.Start();
            if (spellData.Type == SpellType.ThunderStorm)
            {
                offsetY = effect.transform.localPosition.y;
                effect.transform.SetParent(SpellVFXFolderObject.transform, false);
                effect.transform.localScale = effectScale;
            }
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
                yield return visualDelay;
                target = GetStrongest();
                ShowVfx();
                yield return tickDelay;
                tickCount++;
                TickAction();
            } while (tickCount < spellData.Ticks);
        }

        private void ShowVfx()
        {
            switch (SpellData.Type)
            {
                case SpellType.FireBall:
                    break;
                case SpellType.ThunderStorm:
                    if (target != null)
                    {
                        GameObject effectInstance = Instantiate(effect.gameObject, SpellVFXFolderObject.transform);
                        Vector3 targetPos = target.transform.position;
                        targetPos.y += offsetY;
                        effectInstance.transform.position = targetPos;
                        effectInstance.SetActive(true);
                    }
                    break;
            }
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
            if (target != null)
            {
                target.TakeDamage(spellData.Damage);
            }
        }
    }
}
