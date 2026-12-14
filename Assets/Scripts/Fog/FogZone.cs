using System;
using System.Collections.Generic;
using UnityEngine;

namespace workshopTD
{
    [RequireComponent(typeof(Rigidbody))]
    public class FogZone : MonoBehaviour
    {
        private class FogStatus
        {
            public FogStatus(Transform transform) { active = true; this.transform = transform; }
            public bool active;
            private Transform transform;
            public Transform Transform => transform;
        }
        [Serializable]
        private class EnemyEnter
        {
            public int count;
            public EnemyScript enemy;
            public EnemyEnter(EnemyScript e) { count = 1; enemy = e; }
        }

        [SerializeField] private Material fogMaterial;
        [SerializeField] private GameObject fogParticle;
        private FogStatus[] childs;
        private List<EnemyEnter> enemiesList;
        private int ActiveChilds => GetActiveChilds();
        private Bounds bounds;
        public Bounds Bounds => bounds;

        private void Start()
        {
            enemiesList = new();
            bool matSet = fogMaterial != null;
            bool particleSet = fogParticle != null;
            childs = new FogStatus[transform.childCount];
            for (int i = 0, l = transform.childCount; i < l; i++)
            {
                Transform child = transform.GetChild(i);
                if (matSet)
                {
                    Renderer render = child.GetComponent<Renderer>();
                    if (render != null)
                    {
                        render.material = fogMaterial;
                        bounds.Encapsulate(render.bounds);
                    }
                    child.tag = "Fog";
                }
                if (particleSet)
                {
                    GameObject obj = Instantiate(fogParticle, child.transform);
                    ParticleSystem sys = obj.GetComponent<ParticleSystem>();
                    var mod = sys.shape;
                    mod.scale = Vector3.one * 3f;
                    sys.Play();
                }
                childs[i] = new FogStatus(child);
            }
            bounds = CalculateBounds();
        }

        public void LiftFogArea()
        {
            if (TryGetFirstActive(out FogStatus status))
            {
                status.active = false;
                Bounds b = status.Transform.GetComponent<Renderer>().bounds;
                List<EnemyEnter> removeList = new();
                foreach (EnemyEnter enemy in enemiesList)
                {
                    if (b.Contains(enemy.enemy.transform.position))
                    {
                        removeList.Add(enemy);
                    }
                }

                foreach (EnemyEnter item in removeList)
                {
                    RemoveEnemy(item.enemy);
                }
                Destroy(status.Transform.gameObject);
                bounds = CalculateBounds();
            }
        }
        private bool TryGetFirstActive(out FogStatus first)
        {
            first = null;
            for (int i = 0, l = childs.Length; i < l; i++)
            {
                if (childs[i].active)
                {
                    first = childs[i];
                    return true;
                }
            }
            return false;
        }

        #region bounds
        private int GetActiveChilds()
        {
            int count = 0;
            for (int i = 0, l = childs.Length; i < l; i++)
            {
                if (childs[i].active)
                    count++;
            }
            return count;
        }

        private Vector3 GetAverageChildPos()
        {
            if (ActiveChilds == 1)
            {
                foreach (var child in childs)
                {
                    if (child.active)
                    {
                        return child.Transform.position;
                    }
                }
            }

            Vector3 averagePoint = Vector3.zero;
            int l = childs.Length;

            for (int i = 0; i < l; i++)
            {
                if (childs[i].active)
                {
                    averagePoint += childs[i].Transform.position;
                }
            }
            averagePoint /= ActiveChilds;
            return averagePoint;
        }

        private Bounds CalculateBounds()
        {
            Bounds b = new Bounds();
            b.center = GetAverageChildPos();
            for (int i = 0, l = childs.Length; i < l; i++)
            {
                FogStatus status = childs[i];
                if (status.active)
                {
                    //b.Encapsulate(status.Transform.GetComponent<Renderer>().bounds);
                }
            }
            return b;
        }
        #endregion
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyScript e = other.GetComponent<EnemyScript>();
                AddEnemy(e);
            }
        }


        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Enemy"))
            {
                EnemyScript e = other.GetComponent<EnemyScript>();
                RemoveEnemy(e);
            }
        }
        private void ToggleRender(EnemyScript enemy, bool show)
        {
            Renderer renderer = enemy.GetComponent<Renderer>();
            //renderer.enabled = show;
        }

        private void AddEnemy(EnemyScript enemy)
        {
            if (isAdded(enemy, out EnemyEnter count))
            {
                count.count++;
            }
            else
            {
                enemy.SetIsInFog(true);
                ToggleRender(enemy, false);
                EnemyEnter en = new EnemyEnter(enemy);
                enemiesList.Add(en);
            }
        }

        private void RemoveEnemy(EnemyScript enemy)
        {
            if (isAdded(enemy, out EnemyEnter count))
            {
                count.count--;
                if (count.count <= 0)
                {
                    enemy.SetIsInFog(false);
                    ToggleRender(enemy, true);
                    enemiesList.Remove(count);
                }
            }
        }
        private bool isAdded(EnemyScript enemy, out EnemyEnter enemyEnter)
        {
            bool added = false;
            enemyEnter = null;
            for (int i = 0, l = this.enemiesList.Count; i < l; i++)
            {
                enemyEnter = enemiesList[i];
                if (enemy == enemiesList[i].enemy)
                {
                    added = true;
                    break;
                }
            }
            return added;
        }

        private void OnDrawGizmos()
        {
            if (childs != null)
            {
                Vector3 average = GetAverageChildPos();
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(average, 1f);
            }
            if (bounds != null)
            {
                Gizmos.DrawWireCube(bounds.center, bounds.size);
            }
        }
    }
}