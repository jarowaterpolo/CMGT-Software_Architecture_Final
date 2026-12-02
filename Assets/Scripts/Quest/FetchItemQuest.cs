using JJN.ItemSystem;
using UnityEngine;

namespace JJN.QuestSystem.Quests
{
    [CreateAssetMenu(fileName = "FetchItemQuest", menuName = "Quests/FetchItemQuest")]
    public class FetchItemQuest : Quest
    {
        [SerializeField]
        private ItemData itemToFetch;
        private bool _itemFetched;
        public override void UpdateCurrentQuestText()
        {
            if (questText == QuestName) return;
            questText = QuestName;
        }
        public override void Register()
        {
            base.Register();
            _itemFetched = false;
            DroppedItem.onPickupItem += CheckItem;
            ItemContainer.onGetItem += CheckItem;
            UpdateCurrentQuestText();
        }
        public override void Unregister()
        {
            DroppedItem.onPickupItem -= CheckItem;
            ItemContainer.onGetItem -= CheckItem;
        }
        public override void Initialize()
        {
            if (!RegisterEarly)
            {
                Register();
            }
        }

        public override void Evaluate()
        {
            if (IsComplete) return;

            if (_itemFetched)
            {
                CompleteQuest();
                Unregister();
            }
        }

        void CheckItem(Item item)
        {
            if (itemToFetch.id == item.Id)
            {
                _itemFetched = true;
            }
        }

        public FetchItemQuest(string questName) 
        { 
            questText = questName;
        }
    }
}
