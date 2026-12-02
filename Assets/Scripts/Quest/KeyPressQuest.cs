using UnityEngine;

namespace JJN.QuestSystem.Quests
{
    [CreateAssetMenu(fileName = "KeyPressQuest", menuName = "Quests/KeyPressQuest")]
    public class KeyPressQuest : Quest
    {
        [SerializeField]
        private KeyCode[] keysToPress;
        private bool[] _keysPressedState;

        public override void UpdateCurrentQuestText()
        {
            if (questText == QuestName) return;
            questText = QuestName;
        }
        public override void Initialize()
        {
            IsComplete = false;

            UpdateCurrentQuestText();

            if (keysToPress != null)
            {
                _keysPressedState = new bool[keysToPress.Length];
            }
        }

        public override void Evaluate()
        {
            if (IsComplete || keysToPress == null || keysToPress.Length == 0) return;

            for (int i = 0; i < keysToPress.Length; i++)
            {
                if (Input.GetKeyDown(keysToPress[i]))
                {
                    _keysPressedState[i] = true;
                }
            }

            bool allKeysPressed = true;
            for (int i = 0; i < _keysPressedState.Length; i++) 
            { 
                if (!_keysPressedState[i])
                {
                    allKeysPressed = false;
                    break;
                }
            }

            if (allKeysPressed)
            {
                CompleteQuest();
            }
        }
    }
}
