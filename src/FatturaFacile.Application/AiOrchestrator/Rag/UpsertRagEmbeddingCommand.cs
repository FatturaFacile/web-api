// <copyright file="UpsertRagEmbeddingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Indexes (or re-indexes) a business record for the RAG search (Laravel "UpsertEntityRagEmbeddingCommand"): the text is cut into
/// chunks, embedded through the orchestrator and stored in place of the earlier chunks of the record. Sending the same record again
/// replaces it, so a retry is safe; an "Idempotency-Key" header also spares the model call.
/// </summary>
public sealed record UpsertRagEmbeddingCommand : ICommand<UpsertRagEmbeddingResultDto>
{
    /// <summary>Gets the type of the record, for example "invoice" (required).</summary>
    public string? SourceEntityType { get; init; }

    /// <summary>Gets the identifier of the record (required).</summary>
    public string? SourceEntityId { get; init; }

    /// <summary>Gets the text of the record; it must be present, and <see langword="null"/> or blank removes the chunks.</summary>
    public Optional<string?> Text { get; init; }

    /// <summary>Gets the permission a reader needs to see the record, or <see langword="null"/> for every member.</summary>
    public string? RequiredRbacPermission { get; init; }

    /// <summary>Gets the metadata stored with the chunks.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Metadata { get; init; }
}
