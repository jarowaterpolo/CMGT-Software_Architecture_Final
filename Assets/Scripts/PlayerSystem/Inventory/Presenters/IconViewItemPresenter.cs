using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JJN.ItemSystem;

namespace JJN.PlayerSystem.Inventory
{
    /// <summary>
    /// Todo: finish this class, then replace this header with your own class description.
    /// </summary>
    public class IconViewItemPresenter : ItemPresenter
    {
        public Image icon;
        public TMP_Text itemCounter;
        private Item _currentItem;
        private int _currentItemCount;

        public override void PresentItem(Item item, int itemCount)
        {
            //todo: implement this method to present the item as an icon
            //in the grid
            var gridImage = icon.GetComponent<Image>();
            gridImage.sprite = item.itemIcon;
            if (itemCounter != null && item is SpecialItem specialItem && specialItem.isStackable)
            {
                _currentItemCount = itemCount;
                itemCounter.text = "x" + itemCount.ToString();
            }
            _currentItem = item;
        }

        public void DisplayItemInfo()
        {
            //todo: display the item info by modifying ItemInfoDisplayer.itemInfo
            //var itemInfoDisplayer = GetComponent<ItemInfoDisplayer>();
            //itemInfoDisplayer;
            ItemInfoDisplayer.itemInfo = $"{_currentItem.ItemName} \n";

            if (_currentItem is Weapon weapon && weapon.Attack > 0)
            {
                ItemInfoDisplayer.itemInfo += $"{weapon.Attack} Attack \n";
                if (weapon.CritChance > 0)
                {
                    ItemInfoDisplayer.itemInfo += $"{weapon.CritChance}% Crit\n";
                    ItemInfoDisplayer.itemInfo += $"{weapon.CritDamageMult}x Crit damage \n";
                }
            }
            if (_currentItem is Shield shield && shield.Defense > 0)
            {
                ItemInfoDisplayer.itemInfo += $"{shield.Defense} Defense \n";
            }
            if (_currentItem is SpecialItem specialItem && specialItem.isStackable && _currentItemCount > 1)
            {
                if (specialItem.ItemName.Contains("Potion"))
                {
                    ItemInfoDisplayer.itemInfo += $"{specialItem.SpecialItemValue} Heal amount\n";
                }
                else
                {
                    ItemInfoDisplayer.itemInfo += $"this will do something with a value of {specialItem.SpecialItemValue}\n";
                }
                ItemInfoDisplayer.itemInfo += $"you have {_currentItemCount} of them\n";
            }
        }

        public void ClearItemInfo()
        {
            ItemInfoDisplayer.itemInfo = "";
        }
    }
}
