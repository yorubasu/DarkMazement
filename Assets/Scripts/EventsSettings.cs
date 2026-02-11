using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class LocalizedText
{
    public string russianText;
    public string englishText;
}

[System.Serializable]
public class ItemRequirement
{
    public List<ItemID> anyOfThese = new List<ItemID>();
    public List<ItemID> allOfThese = new List<ItemID>();
    public bool consumesItems = false;
}

[System.Serializable]
public class EventNode
{
    public string name;

    [Header("Default Text")]
    public LocalizedText defaultText;

    [Header("Default Choices")]
    public List<EventChoice> defaultChoices = new List<EventChoice>();

    [Header("Item Variants")]
    public List<ItemBasedVariant> itemVariants = new List<ItemBasedVariant>();

    [Header("Events")]
    public UnityEvent onNodeEnter;

    [System.NonSerialized] public bool nodeEnterCalled = false;
}

[System.Serializable]
public class EventChoice
{
    [Header("Choice Text")]
    public LocalizedText choiceText;

    [Header("Requirements")]
    public ItemRequirement itemRequirements = new ItemRequirement();
    public int nextNodeIndex;
    public int moneyCost;

    [Header("Effects")]
    public UnityEvent ChoiseEffect;
}

[System.Serializable]
public class ItemBasedVariant
{
    [Header("Requirements")]
    public ItemRequirement itemRequirements = new ItemRequirement();

    [Header("Alternative Text")]
    public LocalizedText alternativeText;

    [Header("Alternative Choices")]
    public List<EventChoice> alternativeChoices = new List<EventChoice>();
}

public interface IItemIdentifier
{
    ItemID GetItemID();
}