// <copyright file="SearchRagQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.AiOrchestrator.Orchestration;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Handles <see cref="SearchRagQuery"/> (Laravel "SearchRagKnowledgeHandler"): embeds the question and ranks the chunks of the company
/// the caller may read. The company and the permission filter are part of the store query; nothing is filtered after the ranking.
/// </summary>
/// <param name="orchestrator">The orchestrator.</param>
/// <param name="store">The chunk store.</param>
/// <param name="access">The access resolver.</param>
public sealed class SearchRagQueryHandler(IUnifiedAiOrchestrator orchestrator, RagChunkStore store, RagAccessResolver access)
    : IRequestHandler<SearchRagQuery, IReadOnlyList<RagHitDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RagHitDto>> Handle(SearchRagQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RagHitDto>> HandleCoreAsync(SearchRagQuery query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Query))
        {
            throw AiOrchestratorErrors.Prompt();
        }

        var result = await orchestrator.GenerateEmbeddingsAsync([query.Query], cancellationToken).ConfigureAwait(false);
        if (result.Embeddings.Count == 0)
        {
            throw AiOrchestratorErrors.BadResponse();
        }

        var limit = Math.Max(1, Math.Min(query.Limit ?? SearchRagQuery.DefaultLimit, SearchRagQuery.MaxLimit));
        var allowed = await access.ForCallerAsync(cancellationToken).ConfigureAwait(false);
        return await store.SearchAsync(RagChunkStore.Pad(result.Embeddings[0]), allowed, query.EntityTypes, limit, cancellationToken).ConfigureAwait(false);
    }
}
