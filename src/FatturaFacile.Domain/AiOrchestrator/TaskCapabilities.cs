// <copyright file="TaskCapabilities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// The kinds of task the orchestrator routes (Laravel "TaskCapability").
/// </summary>
public static class TaskCapabilities
{
    /// <summary>The longest capability name.</summary>
    public const int MaxLength = 40;

    /// <summary>Conversation with the copilot.</summary>
    public const string ChatCopilot = "ChatCopilot";

    /// <summary>Reading documents with vision models.</summary>
    public const string DocumentVisionOcr = "DocumentVisionOcr";

    /// <summary>Text embeddings for the knowledge search.</summary>
    public const string TextEmbeddingsRag = "TextEmbeddingsRag";

    /// <summary>Code and formula generation.</summary>
    public const string CodeAndFormulaGeneration = "CodeAndFormulaGeneration";

    /// <summary>Anomaly classification.</summary>
    public const string AnomalyClassification = "AnomalyClassification";

    /// <summary>Gets every capability, in the order of the Laravel enum.</summary>
    public static IReadOnlyList<string> All { get; } =
        [ChatCopilot, DocumentVisionOcr, TextEmbeddingsRag, CodeAndFormulaGeneration, AnomalyClassification];

    /// <summary>Determines whether a value is a capability.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for a capability.</returns>
    public static bool IsKnown(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>Determines whether a capability is served by an embedding model.</summary>
    /// <param name="capability">The capability.</param>
    /// <returns><see langword="true"/> for the embeddings.</returns>
    public static bool IsEmbedding(string capability) => string.Equals(capability, TextEmbeddingsRag, StringComparison.Ordinal);

    /// <summary>Determines whether a capability needs at least one image or PDF.</summary>
    /// <param name="capability">The capability.</param>
    /// <returns><see langword="true"/> for the document reading.</returns>
    public static bool NeedsVision(string capability) => string.Equals(capability, DocumentVisionOcr, StringComparison.Ordinal);
}
