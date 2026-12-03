using UnityEngine;

namespace JJN
{
    [CreateAssetMenu(fileName = "DamageType", menuName = "Scriptable Objects/DamageType")]
    public class DamageType : ScriptableObject
    {
        public Color color;
        public GameObject effectPrefab;
    }
}
