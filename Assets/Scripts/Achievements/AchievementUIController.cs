    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
using System.Collections;

namespace JJN.Achievements
{
    public class AchievementUIController : MonoBehaviour
    {
        [SerializeField]
        private Image background;
        [SerializeField]
        private TMP_Text idText;
        [SerializeField]
        private TMP_Text nameText;
        [SerializeField]
        private TMP_Text descriptionText;
        [SerializeField]
        private Image icon;

        [SerializeField]
        private float stayDuration;
        [SerializeField]
        private float fadeDuration;

        private Color _background;
        private Color _id_col;
        private Color _name_col;
        private Color _description_col;
        private Color _icon_col;
        private float _time = 0.0f;
        private void Start()
        {
            _id_col = idText.color;
            _name_col = nameText.color;
            _description_col = descriptionText.color;
            _icon_col = icon.color;
            _background = background.color;

            var col = background.color;
            col.a = 0;
            background.color = col;
            col = _id_col;
            col.a = 0;
            idText.color = col;
            col = _name_col;
            col.a = 0;
            nameText.color = col;
            col = _description_col;
            col.a = 0;
            descriptionText.color = col;
            col = _icon_col;
            col.a = 0;
            icon.color = col;
        }
        public void SetUI(Achievement achievement)
        {
            idText.text = achievement.id.ToString();
            nameText.text = achievement.achievementName;
            descriptionText.text = achievement.description;
            icon.sprite = achievement.sprite;
            icon.color = new(1,1,1,1);
            _icon_col = icon.color;

            // Update the UI layout before scrolling.
            Canvas.ForceUpdateCanvases();

            StopAllCoroutines();
            StartCoroutine(FadeUIIn());
        }
        public IEnumerator FadeUIIn()
        {
            _time = 0;
            _background.a = 0;
            _id_col.a = 0;
            _name_col.a = 0;
            _description_col.a = 0;
            _icon_col.a = 0;

            while (_time < fadeDuration)
            {
                var alpha = _time / fadeDuration;

                _background.a = alpha;
                background.color = _background;

                _id_col.a = alpha;
                idText.color = _id_col;

                _name_col.a = alpha;
                nameText.color = _name_col;

                _description_col.a = alpha;
                descriptionText.color = _description_col;

                _icon_col.a = alpha;
                icon.color = _icon_col;

                _time += Time.deltaTime;
                yield return null;
            }

            _background.a = 1;
            _id_col.a = 1;
            _name_col.a = 1;
            _description_col.a = 1;
            _icon_col.a = 1;

            background.color = _background;
            idText.color = _id_col;
            nameText.color = _name_col;
            descriptionText.color = _description_col;
            icon.color = _icon_col;

            StartCoroutine(FadeUIOut());
        }
        public IEnumerator FadeUIOut()
        {
            _time = 0;
            yield return new WaitForSeconds(stayDuration);

            while (_time < fadeDuration)
            {
                var alpha = 1 - _time / fadeDuration;
                
                _background.a = alpha;
                background.color = _background;

                _id_col.a = alpha;
                idText.color = _id_col;

                _name_col.a = alpha;
                nameText.color = _name_col;

                _description_col.a = alpha;
                descriptionText.color = _description_col;

                _icon_col.a = alpha;
                icon.color = _icon_col;

                _time += Time.deltaTime;
                yield return null;
            }

            _background.a = 0;
            _id_col.a = 0;
            _name_col.a = 0;
            _description_col.a = 0;
            _icon_col.a = 0;

            background.color = _background;
            idText.color = _id_col;
            nameText.color = _name_col;
            descriptionText.color = _description_col;
            icon.color = _icon_col;
        }
    }
}
