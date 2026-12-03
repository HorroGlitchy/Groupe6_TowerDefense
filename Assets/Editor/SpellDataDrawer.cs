using System;
using System.Configuration;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace workshopTD

{
    [CustomEditor(typeof(SpellData)), CanEditMultipleObjects]
    public class SpellDataDrawer : Editor
    {
        #region visualelement
        private EnumField typeElem;
        private FloatField duraElem;
        private FloatField delayElem;
        private VisualElement tickInputContainer;
        private SliderInt tickElem;
        private FloatField intervalElem;
        #endregion

        public override VisualElement CreateInspectorGUI()
        {
            VisualTreeAsset tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Editor/VTA_SpellData.uxml");
            if (tree == null)
            {
                throw new ArgumentException("Failed to load visual tree asset: SpellData");
            }

            VisualElement root = tree.CloneTree();

            typeElem = root.Q<EnumField>("Type");
            tickInputContainer = root.Q("TickSpells");
            if (typeElem != null)
                typeElem.RegisterValueChangedCallback(TypeChange);

            intervalElem = root.Query("TickInterval").Children<FloatField>().First();

            tickElem = root.Q<SliderInt>("tick");
            if (tickElem != null)
                tickElem.RegisterValueChangedCallback(TickChange);

            duraElem = root.Q<FloatField>("Duration");
            if (duraElem != null)
                duraElem.RegisterValueChangedCallback(ValueChange);

            return root;
        }


        private void TickChange(ChangeEvent<int> evt)
        {
            UpdateDelayCount();
        }

        private void ValueChange(ChangeEvent<float> evt)
        {
            UpdateDelayCount();
        }
        private void TypeChange(ChangeEvent<Enum> evt)
        {
            SpellType type = (SpellType)evt.newValue;

            switch (type)
            {
                case SpellType.Blizzard:
                case SpellType.LightRay:
                    tickInputContainer.AddToClassList("hidden");
                    break;
                case SpellType.FireBall:
                case SpellType.ThunderStorm:
                    tickInputContainer.RemoveFromClassList("hidden");
                    break;
            }
        }

        private void UpdateDelayCount()
        {
            int targetCount = serializedObject.targetObjects.Length;
            if (targetCount == 0 || targetCount > 1)
                return;

            SpellData sd = serializedObject.targetObject as SpellData;
            float interval = duraElem.value / tickElem.value;
            intervalElem.value = interval;
        }
    }
}