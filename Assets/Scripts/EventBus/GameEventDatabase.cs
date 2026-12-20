using JJN.Enemy;
using JJN.ItemSystem;
using JJN.QuestSystem.Quests;
using JJN.Skills;
using UnityEngine;
// All game events are listed here


/// <summary>
/// Published by the dying enemy, it contains the enemy object
/// and enemy data
/// </summary>
public class EnemyDieEventData : EventData
{
    public Enemy enemy;
    public string enemyName;
    public GameObject enemyObject;
    public EnemyDieEventData(Enemy pEnemy, GameObject pEnemyObject)
    {
        name = "EnemyDieEvent";
        enemy = pEnemy;
        enemyName = pEnemy.enemyData.enemyName;
        enemyObject = pEnemyObject;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (enemyObject == null)
            return "Enemy object already destroyed";
        else
        {
            return $"Event name: {name} \n" +
                $"An {enemyName} died at position: {enemyObject.transform.position} \n" +
                $"Enemy gave xp: {enemy.enemyData.XP}";
        }
    }
}

/// <summary>
/// Published by the player when trying to open a item container, it contains the player _transform
/// </summary>
public class OpenItemContainerEventData : EventData
{
    public Transform playerTransform;
    public OpenItemContainerEventData(Transform pPlayerTransform)
    {
        name = "OpenItemContainerEvent";
        playerTransform = pPlayerTransform;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (playerTransform == null)
            return "player not found";
        else
        {
            return "Event name: " + name + "\n" +
                   "Cast at player position: " + playerTransform.position + "\n";
        }
    }
}

/// <summary>
/// Published by the player when trying to equip a new item
/// </summary>
public class EquipItemEventData : EventData
{
    public Item itemToEquip;
    public EquipItemEventData(Item pItem)
    {
        name = "OpenItemContainerEvent";
        itemToEquip = pItem;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (itemToEquip == null)
            return "no item or null";
        else
        {
            return "Event name: " + name + "\n" +
                   "equip event run with: " + itemToEquip.ItemName + "\n";
        }
    }
}

/// <summary>
/// Published by the weapon controller, it contains the position of the user
/// and the weapon data
/// </summary>

public class AttackEventData : EventData
{
    public Weapon weaponData;
    public int buffValue;
    public GameObject weaponUser;
    public AttackEventData(Weapon pWeaponData, int pBuffValue,GameObject pWeaponUser)
    {
        name = "AttackEvent";
        weaponData = pWeaponData;
        buffValue = pBuffValue;
        weaponUser = pWeaponUser;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        var eventString = "Event name: " + name + "\n" +
            $"Weapon: {weaponData.ItemName} used by: " + weaponUser.name + "\n";
        if ( buffValue > 0)
        {
            eventString += $"And damage was buffed by: {buffValue} \n";
        }
        return eventString;
    }
}

public class DefendEventData : EventData
{
    public Shield shieldData;
    public int buffValue;
    public GameObject shieldUser;
    public bool isBlocking;
    public DefendEventData(Shield pShieldData, int pBuffValue, GameObject pShieldUser, bool pIsBlocking)
    {
        name = "DefendEvent";
        shieldData = pShieldData;
        buffValue = pBuffValue;
        shieldUser = pShieldUser;
        isBlocking = pIsBlocking;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        var eventString = "Event name: " + name + "\n" +
            $"Shield: {shieldData.ItemName} used by: " + shieldUser.name;
        if (buffValue > 0)
        {
            eventString += $"And defence was buffed by: {buffValue} \n";
        }
        return eventString;
    }

}

public class ItemUseEventData : EventData
{
    public SpecialItem itemData;
    public GameObject itemUser;
    public ItemUseEventData(SpecialItem pItemData, GameObject pItemUser)
    {
        name = "UseItemEvent";
        itemData = pItemData;
        itemUser = pItemUser;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        return "Event name: " + name + "\n" +
            $"Item: {itemData.ItemName} used by: " + itemUser.name;
    }

}

public class QuestEventData : EventData
{
    public Quest currentQuest;
    public bool questIsComplete;
    public QuestEventData(Quest pCurrentQuest, bool pQuestIsComplete)
    {
        name = "QuestEvent";
        currentQuest = pCurrentQuest;
        questIsComplete = pQuestIsComplete;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        return "Event name: " + name + "\n" +
            $"current quest is = {currentQuest} and completed = " + questIsComplete;
    }

}

/// <summary>
/// Published by the player when trying to open a item container, it contains the player _transform
/// </summary>
public class PickupItemEventData : EventData
{
    public Transform playerTransform;
    public PickupItemEventData(Transform pPlayerTransform)
    {
        name = "PickupItemEvent";
        playerTransform = pPlayerTransform;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (playerTransform == null)
            return "player not found";
        else
        {
            return "Event name: " + name + "\n" +
                   "Cast at player position: " + playerTransform.position + "\n";
        }
    }
}

/// <summary>
/// Published by the player when entering a gate to go to the next stage
/// </summary>
public class AdvanceStageEventData : EventData
{
    public Transform playerTransform;
    public AdvanceStageEventData(Transform pPlayerTransform)
    {
        name = "AdvanceStageEvent";
        playerTransform = pPlayerTransform;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (playerTransform == null)
            return "player not found";
        else
        {
            return "Event name: " + name + "\n" +
                   "Cast at player position: " + playerTransform.position + "\n";
        }
    }
}

/// <summary>
/// Published by anything using a skill
/// </summary>
public class SkillEventData : EventData
{
    public Transform casterTransform;
    public ActiveSkill usedSkill;
    public GameObject target;
    public SkillEventData(Transform pPlayerTransform, ActiveSkill skill, GameObject target = null)
    {
        name = "SkillEvent";
        casterTransform = pPlayerTransform;
        usedSkill = skill;
        this.target = target;
    }

    //Overriding ToString method to display event information for debugging
    public override string ToString()
    {
        if (casterTransform == null || usedSkill == null)
            return "caster or skill not found";
        else
        {
            return "Event name: " + name + "\n" +
                   "Cast at position: " + casterTransform.position + "\n" +
                    "Casted: " + usedSkill.name + "\n";
        }
    }
}