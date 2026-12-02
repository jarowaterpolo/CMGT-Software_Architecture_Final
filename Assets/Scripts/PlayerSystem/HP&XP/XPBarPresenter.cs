using PlayerSystem.Values;
using UnityEngine;
using UnityEngine.UI;

namespace JJN.PlayerSystem.Presenters
{
    public class XPBarPresenter : MonoBehaviour
    {
        private Image _xpBar;

        public void SetXPBarValue(int currentXP, int maxXP)
        {
            if (_xpBar == null)
            {
                _xpBar = GetComponent<Image>();
                _xpBar.fillAmount = 0f;
            }
            else
            {
                _xpBar.fillAmount = (float)currentXP / (float)maxXP;
            }
        }

        private void OnEnable()
        {
            PlayerXPController.OnXPChange += SetXPBarValue;
        }

        private void OnDisable()
        {
            PlayerXPController.OnXPChange -= SetXPBarValue;
        }
    }
}
