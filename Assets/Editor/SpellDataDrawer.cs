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
        #region spell data
        private EnumField typeElem;
        private FloatField duraElem;
        private Slider slowElem;
        private IntegerField dmgElem;
        #endregion

        #region tick elem
        private VisualElement tickInputContainer;
        private IntegerField tickDmgElem;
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
            FetchElems(root);
            SetupCallbacks();

            return root;
        }

        private void FetchElems(VisualElement root)
        {
            typeElem = root.Q<EnumField>("Type");
            tickInputContainer = root.Q("TickSpells");
            intervalElem = root.Query("TickInterval").Children<FloatField>().First();
            slowElem = root.Q<Slider>("Slow");
            dmgElem = root.Q<IntegerField>("Damage");
            tickDmgElem = root.Q<IntegerField>("TickDamage");
            tickElem = root.Q<SliderInt>("tick");
            duraElem = root.Q<FloatField>("Duration");
        }

        private void SetupCallbacks()
        {
            if (typeElem != null)
                typeElem.RegisterValueChangedCallback(TypeChange);

            if (tickElem != null)
                tickElem.RegisterValueChangedCallback(TickChange);

            if (duraElem != null)
                duraElem.RegisterValueChangedCallback(ValueChange);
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
                    ElemDisplayToggle(tickInputContainer, false);
                    break;

                case SpellType.FireBall:
                case SpellType.ThunderStorm:
                    ElemDisplayToggle(dmgElem, true);
                    ElemDisplayToggle(tickInputContainer, true);
                    break;
            }

            bool isBliz = (type == SpellType.Blizzard);
            bool isFire = (type == SpellType.FireBall);
            ElemDisplayToggle(dmgElem, !isBliz);
            ElemDisplayToggle(slowElem, isBliz);
            ElemDisplayToggle(tickDmgElem, isFire);
        }

        private void ElemDisplayToggle(VisualElement elem, bool show)
        {
            if (show)
            {
                elem.RemoveFromClassList("hidden");
            }
            else
            {
                elem.AddToClassList("hidden");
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