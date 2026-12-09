// <copyright file="SearchRagQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Similarity search over the records the caller may read (Laravel "SearchRagKnowledgeQuery"): the question is embedded through the
/// orchestrator and the chunks of the company the caller may read are ranked.
/// </summary>
public sealed record SearchRagQuery : IQuery<IReadOnlyList<RagHitDto>>
{
    /// <summary>The number of hits returned when none is asked for.</summary>
    public const int DefaultLimit = 8;

    /// <summary>The largest number of hits.</summary>
    public const int MaxLimit = 50;

    /// <summary>Gets the question (required, at most 20000 characters).</summary>
    public string? Query { get; init; }

    /// <summary>Gets the record types to search, at most 20; every type when absent.</summary>
    public IReadOnlyList<string>? EntityTypes { get; init; }

    /// <summary>Gets the number of hits, from 1 to 50 (default 8).</summary>
    public int? Limit { get; init; }
}
