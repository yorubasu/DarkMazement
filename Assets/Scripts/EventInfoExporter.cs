using System.Text;
using UnityEngine;
using System.Collections.Generic;

public class EventInfoExporter : MonoBehaviour
{
    public EventManager EventManager;
    public List<EventNode> eventNodes;


    /*private void Start()
    {
        eventNodes = EventManager.eventNodes;
        GetEventInfoAsText();
        SaveEventInfoToFile(Application.dataPath + "/event_info.txt");
    }*/
    public string GetEventInfoAsText()
    {
        StringBuilder sb = new StringBuilder();

        if (EventManager == null || eventNodes == null || eventNodes.Count == 0)
        {
            eventNodes = EventManager.eventNodes;
        }

        sb.AppendLine("=== EVENT MANAGER CONFIGURATION ===");
        sb.AppendLine($"Total Events: {eventNodes.Count}");
        sb.AppendLine();

        for (int i = 0; i < eventNodes.Count; i++)
        {
            AppendEventNodeInfo(sb, eventNodes[i], i);
        }

        return sb.ToString();
    }

    private void AppendEventNodeInfo(StringBuilder sb, EventNode node, int index)
    {
        sb.AppendLine($"=== EVENT NODE {index}: {node.name} ===");
        sb.AppendLine($"Default Text: {node.defaultText}");
        sb.AppendLine($"OnNodeEnter Events: {node.onNodeEnter.GetPersistentEventCount()} registered");
        sb.AppendLine();

        // Default choices
        sb.AppendLine("--- DEFAULT CHOICES ---");
        if (node.defaultChoices.Count == 0)
        {
            sb.AppendLine("No default choices");
        }
        else
        {
            for (int i = 0; i < node.defaultChoices.Count; i++)
            {
                AppendChoiceInfo(sb, node.defaultChoices[i], i, "Default");
            }
        }
        sb.AppendLine();

        // Item-based variants
        sb.AppendLine("--- ITEM-BASED VARIANTS ---");
        if (node.itemVariants.Count == 0)
        {
            sb.AppendLine("No item-based variants");
        }
        else
        {
            for (int i = 0; i < node.itemVariants.Count; i++)
            {
                AppendVariantInfo(sb, node.itemVariants[i], i);
            }
        }

        sb.AppendLine();
    }

    private void AppendVariantInfo(StringBuilder sb, ItemBasedVariant variant, int index)
    {
        sb.AppendLine($"Variant {index}:");
        sb.AppendLine($"  Alternative Text: {variant.alternativeText}");
        sb.AppendLine($"  Requirements: {GetRequirementInfo(variant.itemRequirements)}");

        sb.AppendLine($"  Alternative Choices ({variant.alternativeChoices.Count}):");
        if (variant.alternativeChoices.Count == 0)
        {
            sb.AppendLine("    No alternative choices");
        }
        else
        {
            for (int i = 0; i < variant.alternativeChoices.Count; i++)
            {
                AppendChoiceInfo(sb, variant.alternativeChoices[i], i, "Alternative", "    ");
            }
        }
    }

    private void AppendChoiceInfo(StringBuilder sb, EventChoice choice, int index, string type, string indent = "")
    {
        sb.AppendLine($"{indent}{type} Choice {index}:");
        sb.AppendLine($"{indent}  Text: {choice.choiceText}");
        sb.AppendLine($"{indent}  Next Node: {choice.nextNodeIndex}");
        sb.AppendLine($"{indent}  Money Cost: {choice.moneyCost}");
        sb.AppendLine($"{indent}  Requirements: {GetRequirementInfo(choice.itemRequirements)}");
        sb.AppendLine($"{indent}  Choice Events: {choice.ChoiseEffect.GetPersistentEventCount()} registered");
        sb.AppendLine();
    }

    private string GetRequirementInfo(ItemRequirement requirement)
    {
        List<string> parts = new List<string>();

        if (requirement.anyOfThese != null && requirement.anyOfThese.Count > 0)
        {
            parts.Add($"Any of: {string.Join(", ", requirement.anyOfThese)}");
        }

        if (requirement.allOfThese != null && requirement.allOfThese.Count > 0)
        {
            parts.Add($"All of: {string.Join(", ", requirement.allOfThese)}");
        }

        if (parts.Count == 0)
        {
            parts.Add("No requirements");
        }

        parts.Add($"Consumes: {requirement.consumesItems}");

        return string.Join("; ", parts);
    }

    // Метод для вывода информации в консоль
    public void PrintEventInfoToConsole()
    {
        Debug.Log(GetEventInfoAsText());
    }

    // Метод для сохранения в файл
    public void SaveEventInfoToFile(string filePath)
    {
        string eventInfo = GetEventInfoAsText();
        System.IO.File.WriteAllText(filePath, eventInfo);
        Debug.Log($"Event info saved to: {filePath}");
    }
}