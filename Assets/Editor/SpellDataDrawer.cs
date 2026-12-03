using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace workshopTD

{
    [CustomEditor(typeof(SpellData)), CanEditMultipleObjects]
    public class SpellDataDrawer : Editor
    {
        private EnumField typeElem;
        private VisualElement tickInputContainer;
        private SliderInt tickElem;
        private FloatField duraElem;
        private FloatField intervalElem;
        public override VisualElement CreateInspectorGUI()
        {
            VisualTreeAsset tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Editor/VTA_SpellData.uxml");
            if (tree == null)
            {
                throw new System.ArgumentException("Failed to load visual tree asset: SpellData");
            }

            VisualElement root = tree.CloneTree();

            typeElem = root.Q<EnumField>("Type");
            tickInputContainer = root.Q("TickSpells");
            if (typeElem != null)
                typeElem.RegisterValueChangedCallback(TypeChange);

            tickElem = root.Q<SliderInt>("tick");
            duraElem = root.Q<FloatField>("duration");
            intervalElem = root.Query("TickInterval").Children<FloatField>().First();

            if (tickElem != null)
                tickElem.RegisterValueChangedCallback(TickChange);

            if (duraElem != null)
                duraElem.RegisterValueChangedCallback(ValueChange);
            return root;
        }


        private void TickChange(ChangeEvent<int> evt)
        {
            UpdateDelayeCount();
        }

        private void ValueChange(ChangeEvent<float> evt)
        {
            UpdateDelayeCount();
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

        private void UpdateDelayeCount()
        {
            float interval = duraElem.value / tickElem.value;
            intervalElem.value = interval;
        }

    }
}