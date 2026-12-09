// <copyright file="IGovernedQueryExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// The governed executor of the contextual copilot (Laravel "ExecuteGovernedSemanticQuery" and "SemanticEntityRegistry"). The model only
/// chooses an entity, fields, filters and metrics from a closed registry; the executor runs the structured query scoped to the tenant,
/// with bound parameters, refusing restricted fields. It has no write path. The registry belongs to the copilot module, which is not
/// migrated yet, so the infrastructure registers a default with an empty registry that refuses every query.
/// </summary>
public interface IGovernedQueryExecutor
{
    /// <summary>Gets the entities of the closed registry.</summary>
    public IReadOnlyList<GovernedEntity> Entities { get; }

    /// <summary>Runs a structured query.</summary>
    /// <param name="query">The query, already cleaned to the keys of the query language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The query is not permitted.</exception>
    public Task<GovernedQueryResult> ExecuteAsync(JsonObject query, CancellationToken cancellationToken);
}
