using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;

public class EventNodeTextImporter : MonoBehaviour
{
    public EventManager eventManager;

    [TextArea(10, 20)]
    public string importText;

    [ContextMenu("Import Text to Nodes")]
    public void ImportTextToNodes()
    {
        if (eventManager == null)
        {
            Debug.LogError("EventManager reference is missing!");
            return;
        }

        if (string.IsNullOrEmpty(importText))
        {
            Debug.LogError("Import text is empty!");
            return;
        }

        // Разделяем текст на ноды
        string[] nodeBlocks = importText.Split(new string[] { "=== EVENT NODE" }, System.StringSplitOptions.RemoveEmptyEntries);

        int processedNodes = 0;
        int skippedNodes = 0;

        foreach (string nodeBlock in nodeBlocks)
        {
            if (string.IsNullOrWhiteSpace(nodeBlock)) continue;

            // Парсим номер нода
            Match nodeMatch = Regex.Match(nodeBlock, @"^\s*(\d+):");
            if (!nodeMatch.Success) continue;

            int nodeIndex = int.Parse(nodeMatch.Groups[1].Value);

            if (nodeIndex >= eventManager.eventNodes.Count)
            {
                Debug.LogWarning($"Node index {nodeIndex} is out of range. Total nodes: {eventManager.eventNodes.Count}");
                skippedNodes++;
                continue;
            }

            EventNode node = eventManager.eventNodes[nodeIndex];

            // Парсим основной текст
            Match defaultTextMatch = Regex.Match(nodeBlock, @"Default Text:\s*(.*?)\r?\n\*([^*]+)\*", RegexOptions.Singleline);
            if (defaultTextMatch.Success)
            {
                string russianText = defaultTextMatch.Groups[1].Value.Trim();
                string englishText = defaultTextMatch.Groups[2].Value.Trim();

                if (node.defaultText == null)
                    node.defaultText = new LocalizedText();

                node.defaultText.russianText = russianText;
                node.defaultText.englishText = englishText;
            }

            // Парсим выборы по умолчанию (только тексты, не создаем новые выборы)
            UpdateDefaultChoicesTexts(nodeBlock, node.defaultChoices);

            // Парсим варианты с предметами (только тексты, не создаем новые варианты)
            UpdateVariantsTexts(nodeBlock, node);

            processedNodes++;
        }

        Debug.Log($"Import completed! Processed: {processedNodes}, Skipped: {skippedNodes}");
    }

    private void UpdateDefaultChoicesTexts(string nodeBlock, List<EventChoice> choices)
    {
        int choicesStart = nodeBlock.IndexOf("--- DEFAULT CHOICES ---");
        if (choicesStart == -1) return;

        string choicesSection = nodeBlock.Substring(choicesStart);

        // Ищем все выборы в секции
        MatchCollection choiceMatches = Regex.Matches(choicesSection, @"Text:\s*(.*?)\r?\n\*([^*]+)\*", RegexOptions.Singleline);

        // Обновляем тексты существующих выборов
        for (int i = 0; i < choices.Count && i < choiceMatches.Count; i++)
        {
            Match match = choiceMatches[i];
            string russianText = match.Groups[1].Value.Trim();
            string englishText = match.Groups[2].Value.Trim();

            if (choices[i].choiceText == null)
                choices[i].choiceText = new LocalizedText();

            choices[i].choiceText.russianText = russianText;
            choices[i].choiceText.englishText = englishText;
        }

        if (choiceMatches.Count != choices.Count)
        {
            Debug.LogWarning($"Mismatch in choices count: found {choiceMatches.Count} in text, but node has {choices.Count} choices");
        }
    }

    private void UpdateVariantsTexts(string nodeBlock, EventNode node)
    {
        int variantsStart = nodeBlock.IndexOf("--- ITEM-BASED VARIANTS ---");
        if (variantsStart == -1) return;

        string variantsSection = nodeBlock.Substring(variantsStart);

        // Ищем все варианты
        MatchCollection variantMatches = Regex.Matches(variantsSection, @"Alternative Text:\s*(.*?)\r?\n\*([^*]+)\*", RegexOptions.Singleline);

        // Обновляем тексты существующих вариантов
        for (int i = 0; i < node.itemVariants.Count && i < variantMatches.Count; i++)
        {
            Match match = variantMatches[i];
            string russianText = match.Groups[1].Value.Trim();
            string englishText = match.Groups[2].Value.Trim();

            if (node.itemVariants[i].alternativeText == null)
                node.itemVariants[i].alternativeText = new LocalizedText();

            node.itemVariants[i].alternativeText.russianText = russianText;
            node.itemVariants[i].alternativeText.englishText = englishText;

            // Также обновляем тексты выборов для вариантов, если они есть
            UpdateVariantChoicesTexts(variantsSection, node.itemVariants[i].alternativeChoices, i);
        }

        if (variantMatches.Count != node.itemVariants.Count)
        {
            Debug.LogWarning($"Mismatch in variants count: found {variantMatches.Count} in text, but node has {node.itemVariants.Count} variants");
        }
    }

    private void UpdateVariantChoicesTexts(string variantsSection, List<EventChoice> variantChoices, int variantIndex)
    {
        // Ищем выборы для конкретного варианта
        string variantPattern = $"Alternative Text:[^*]+\\*[^*]+\\*\\s*Alternative Choices:";
        Match variantMatch = Regex.Match(variantsSection, variantPattern, RegexOptions.Singleline);

        if (!variantMatch.Success) return;

        int choicesStart = variantMatch.Index + variantMatch.Length;
        string choicesText = variantsSection.Substring(choicesStart);

        // Ищем все выборы после "Alternative Choices:"
        MatchCollection choiceMatches = Regex.Matches(choicesText, @"Text:\s*(.*?)\r?\n\*([^*]+)\*", RegexOptions.Singleline);

        // Обновляем тексты существующих выборов варианта
        for (int i = 0; i < variantChoices.Count && i < choiceMatches.Count; i++)
        {
            Match match = choiceMatches[i];
            string russianText = match.Groups[1].Value.Trim();
            string englishText = match.Groups[2].Value.Trim();

            if (variantChoices[i].choiceText == null)
                variantChoices[i].choiceText = new LocalizedText();

            variantChoices[i].choiceText.russianText = russianText;
            variantChoices[i].choiceText.englishText = englishText;
        }

        if (choiceMatches.Count != variantChoices.Count)
        {
            Debug.LogWarning($"Mismatch in variant choices count: found {choiceMatches.Count} in text, but variant has {variantChoices.Count} choices");
        }
    }

    [ContextMenu("Clear All Node Texts")]
    public void ClearAllNodeTexts()
    {
        if (eventManager == null)
        {
            Debug.LogError("EventManager reference is missing!");
            return;
        }

        foreach (EventNode node in eventManager.eventNodes)
        {
            if (node.defaultText != null)
            {
                node.defaultText.russianText = "";
                node.defaultText.englishText = "";
            }

            foreach (var choice in node.defaultChoices)
            {
                if (choice.choiceText != null)
                {
                    choice.choiceText.russianText = "";
                    choice.choiceText.englishText = "";
                }
            }

            foreach (var variant in node.itemVariants)
            {
                if (variant.alternativeText != null)
                {
                    variant.alternativeText.russianText = "";
                    variant.alternativeText.englishText = "";
                }

                foreach (var choice in variant.alternativeChoices)
                {
                    if (choice.choiceText != null)
                    {
                        choice.choiceText.russianText = "";
                        choice.choiceText.englishText = "";
                    }
                }
            }
        }

        Debug.Log("All node texts cleared!");
    }

    [ContextMenu("Validate Import")]
    public void ValidateImport()
    {
        if (eventManager == null)
        {
            Debug.LogError("EventManager reference is missing!");
            return;
        }

        int emptyNodes = 0;
        int nodesWithText = 0;

        for (int i = 0; i < eventManager.eventNodes.Count; i++)
        {
            EventNode node = eventManager.eventNodes[i];
            bool hasText = node.defaultText != null &&
                          !string.IsNullOrEmpty(node.defaultText.russianText) &&
                          !string.IsNullOrEmpty(node.defaultText.englishText);

            if (hasText)
            {
                nodesWithText++;
                Debug.Log($"Node {i}: OK - {node.defaultText.russianText}");
            }
            else
            {
                emptyNodes++;
                Debug.LogWarning($"Node {i}: EMPTY");
            }
        }

        Debug.Log($"Validation complete: {nodesWithText} nodes with text, {emptyNodes} empty nodes");
    }

    [ContextMenu("Print Node Structure")]
    public void PrintNodeStructure()
    {
        if (eventManager == null)
        {
            Debug.LogError("EventManager reference is missing!");
            return;
        }

        for (int i = 0; i < eventManager.eventNodes.Count; i++)
        {
            EventNode node = eventManager.eventNodes[i];
            Debug.Log($"Node {i}: {node.defaultChoices.Count} default choices, {node.itemVariants.Count} variants");

            foreach (var variant in node.itemVariants)
            {
                Debug.Log($"  Variant: {variant.alternativeChoices.Count} alternative choices");
            }
        }
    }
}