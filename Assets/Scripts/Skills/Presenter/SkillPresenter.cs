using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JJN.Skills
{
    public class SkillPresenter : MonoBehaviour
    {
        [SerializeField]
        private Image iconImage;
        [SerializeField]
        private TMP_Text skillNum;
        public void Init(ref Skill skill, int useNum)
        {
            iconImage.sprite = skill.icon;
            skillNum.text = useNum.ToString();
        }
    }
}
