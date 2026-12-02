using PlayerSystem.Values;
using TMPro;
using UnityEngine;

namespace JJN.PlayerSystem.Presenters
{
    public class XPLVLTextPresenter : MonoBehaviour
    {
        private TMP_Text _lvlText;
        public void SetLvlText(int lvl, int maxLvl)
        {
            if (_lvlText == null)
            {
                _lvlText = GetComponent<TMP_Text>();
            }

            if (lvl > maxLvl)
            {
                _lvlText.text = $"MaxLvl";
            }
            else
            {
                _lvlText.text = $"Lvl:{lvl}";
            }
        }
        private void OnEnable()
        {
            PlayerXPController.OnLevelUp += SetLvlText;
        }

        private void OnDisable()
        {
            PlayerXPController.OnLevelUp -= SetLvlText;
        }
    }
}
