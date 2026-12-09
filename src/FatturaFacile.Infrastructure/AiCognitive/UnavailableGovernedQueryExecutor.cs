// <copyright file="UnavailableGovernedQueryExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Copilot;

namespace FatturaFacile.Infrastructure.AiCognitive;

/// <summary>
/// The default <see cref="IGovernedQueryExecutor"/>: the closed registry of the copilot module is not migrated yet, so there is no entity
/// to query and every query is refused. A deployment (or the copilot module) replaces it.
/// </summary>
public sealed class UnavailableGovernedQueryExecutor : IGovernedQueryExecutor
{
    /// <inheritdoc/>
    public IReadOnlyList<GovernedEntity> Entities => [];

    /// <inheritdoc/>
    public Task<GovernedQueryResult> ExecuteAsync(JsonObject query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        throw AiCognitiveErrors.RefusedQuery("The data registry of the copilot is not available in this API yet.");
    }
}
