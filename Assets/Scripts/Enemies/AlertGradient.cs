using UnityEngine;

namespace workshopTD
{
    [CreateAssetMenu(fileName = "AlertGradient", menuName = "Scriptable Objects/Alert Gradient")]
    public class AlertGradient : ScriptableObject
    {
        [SerializeField] private Gradient gradient;
        public Gradient Value => gradient;
    }
}