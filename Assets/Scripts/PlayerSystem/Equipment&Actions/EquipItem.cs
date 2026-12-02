using UnityEngine;
using JJN.ItemSystem;

namespace JJN.PlayerSystem.Inventory
{
    public class EquipItem : MonoBehaviour
    {
        public Item currentItem;
        
        public void EquipCurrentItem()
        {
            //Debug.Log($"try to equip {_currentItem}");
            EventBus<EquipItemEventData>.Publish(new EquipItemEventData(currentItem));
        }
    }
}
