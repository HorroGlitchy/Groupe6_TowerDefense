using UnityEngine;
using UnityEngine.Serialization;

namespace workshopTD
{
    [RequireComponent(typeof(Renderer)), ExecuteAlways]
    public class SpellDebug_Data : MonoBehaviour
    {
        [SerializeField]
        private SpellData data;
        public Material circleMat;
        public Material boxMat;

        private Renderer renderer;

        private void Awake()
        {
            ResetListener();
        }

        private void ResetListener()
        {
            data.validation.RemoveListener(ValueChanged);
            data.validation.AddListener(ValueChanged);
        }

        private void OnValidate()
        {
            ResetListener();
            ValueChanged();
        }
        private void OnEnable()
        {
            ResetListener();
        }

        private void OnDisable()
        {
            data.validation.RemoveListener(ValueChanged);
        }


        private void ValueChanged()
        {
            renderer = GetComponent<Renderer>();
            switch (data.Shape)
            {
                case SpellShape.Circle:
                    renderer.material = circleMat;
                    break;
                case SpellShape.Box:
                    renderer.material = boxMat;
                    break;
            }
            transform.localScale = data.Size;
        }
    }
}