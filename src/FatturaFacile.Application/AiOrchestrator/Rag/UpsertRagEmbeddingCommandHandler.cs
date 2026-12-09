// <copyright file="UpsertRagEmbeddingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using FatturaFacile.Domain.AiOrchestrator;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Handles <see cref="UpsertRagEmbeddingCommand"/> (Laravel "UpsertEntityRagEmbeddingHandler"): chunks the text of a record, embeds the
/// chunks through the orchestrator (routing, residency, budget and PII guardrail apply) and replaces the stored chunks of the record.
/// The embeddings are computed before anything is stored.
/// </summary>
/// <param name="orchestrator">The orchestrator.</param>
/// <param name="store">The chunk store.</param>
public sealed partial class UpsertRagEmbeddingCommandHandler(IUnifiedAiOrchestrator orchestrator, RagChunkStore store)
    : IRequestHandler<UpsertRagEmbeddingCommand, UpsertRagEmbeddingResultDto>
{
    /// <summary>The largest number of chunks of a record (Laravel "ai_orchestrator.rag.max_chunks_per_entity").</summary>
    public const int MaxChunksPerEntity = 200;

    private const int MatchTimeoutMilliseconds = 2000;

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9_.\-]{0,79}$", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex EntityTypeRule { get; }

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9_.\-*]{0,119}$", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex PermissionRule { get; }

    /// <inheritdoc/>
    public Task<UpsertRagEmbeddingResultDto> Handle(UpsertRagEmbeddingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? MetadataOf(UpsertRagEmbeddingCommand command, AiOrchestrationResult? result)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var (key, value) in command.Metadata ?? new Dictionary<string, JsonElement>(StringComparer.Ordinal))
        {
            metadata[key] = value;
        }

        if (result is not null)
        {
            _ = metadata.TryAdd("embedding_provider", result.Provider);
            _ = metadata.TryAdd("embedding_model", result.Model);
        }

        return metadata.Count == 0 ? null : JsonSerializer.Serialize(metadata);
    }

    private static void EnsureValid(UpsertRagEmbeddingCommand command)
    {
        if (!EntityTypeRule.IsMatch(command.SourceEntityType!) || string.IsNullOrWhiteSpace(command.SourceEntityId) || command.SourceEntityId.Length > RagVectorDocumentChunk.SourceIdMaxLength)
        {
            throw AiOrchestratorErrors.RagEntity();
        }

        if (command.RequiredRbacPermission is not null && !PermissionRule.IsMatch(command.RequiredRbacPermission))
        {
            throw AiOrchestratorErrors.RagPermission();
        }
    }

    private async Task<UpsertRagEmbeddingResultDto> HandleCoreAsync(UpsertRagEmbeddingCommand command, CancellationToken cancellationToken)
    {
        EnsureValid(command);
        var type = command.SourceEntityType!;
        var entityId = command.SourceEntityId!;
        var texts = TextChunker.Chunk(command.Text.Value ?? string.Empty);
        if (texts.Count > MaxChunksPerEntity)
        {
            throw AiOrchestratorErrors.TooManyChunks(MaxChunksPerEntity);
        }

        if (texts.Count == 0)
        {
            await store.ReplaceAsync(type, entityId, command.RequiredRbacPermission, [], metadataJson: null, cancellationToken).ConfigureAwait(false);
            return new UpsertRagEmbeddingResultDto(Chunks: 0, Provider: null, Model: null, InputTokens: 0, CostEstimator.Format(0m), Currency: null, PiiRedactedCount: 0);
        }

        var result = await orchestrator.GenerateEmbeddingsAsync(texts, cancellationToken).ConfigureAwait(false);
        if (result.Embeddings.Count != texts.Count)
        {
            throw AiOrchestratorErrors.BadResponse();
        }

        var chunks = texts.Select((text, index) => new ChunkInput(text, RagChunkStore.Pad(result.Embeddings[index]))).ToList();
        await store.ReplaceAsync(type, entityId, command.RequiredRbacPermission, chunks, MetadataOf(command, result), cancellationToken).ConfigureAwait(false);
        return new UpsertRagEmbeddingResultDto(Chunks: chunks.Count, result.Provider, result.Model, result.InputTokens, result.Cost, result.Currency, result.PiiRedactedCount);
    }
}
