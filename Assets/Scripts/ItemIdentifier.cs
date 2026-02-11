using UnityEngine;

public class ItemIdentifier : MonoBehaviour, IItemIdentifier
{
    public ItemID itemID;

    public ItemID GetItemID()
    {
        return itemID;
    }
}