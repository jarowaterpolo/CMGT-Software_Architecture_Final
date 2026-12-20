using UnityEngine;

namespace JJN.Skills
{
    public abstract class Skill : ScriptableObject
    {
        [Header("visuals")]
        public Sprite icon;
        public int id;

        [HideInInspector]
        public bool unlocked;
    }
}
