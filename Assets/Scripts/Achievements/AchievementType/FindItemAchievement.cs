using JJN.ItemSystem;
using JJN.PlayerSystem.Inventory;
using PlayerSystem.Values;
using UnityEngine;

namespace JJN.Achievements
{
    [CreateAssetMenu(fileName = "FindItemAchievement", menuName = "Achievements/FindItemAchievement")]
    public class FindItemAchievement : Achievement
    {
        [SerializeField]
        private ItemData itemToFind;
        private bool _itemFound;

        void CheckItem(Item item)
        {
            if (itemToFind.id == item.Id)
            {
                _itemFound = true;
            }
        }
        public override void Initialize()
        {
            base.Initialize();
            _itemFound = false;
            DroppedItem.onPickupItem += CheckItem;
            ItemContainer.onGetItem += CheckItem;
        }
        public override void Evaluate()
        {
            if (achieved) return;

            if (_itemFound)
            {
                AchieveAchievement();
                DroppedItem.onPickupItem -= CheckItem;
                ItemContainer.onGetItem -= CheckItem;
            }
        }
    }
}
