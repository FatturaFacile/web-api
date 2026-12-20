// <copyright file="ICatalogueQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// One safe question the assistant can answer: written in code, parameterized, and scoped to the active tenant.
/// Nothing a person or model types ever becomes part of a query, except the validated integer parameters declared here.
/// </summary>
public interface ICatalogueQuery
{
    /// <summary>
    /// Gets the stable key of the query.
    /// </summary>
    public string Key { get; }

    /// <summary>
    /// Gets the module key whose read access gates this query.
    /// </summary>
    public string Module { get; }

    /// <summary>
    /// Gets the human description of the query.
    /// </summary>
    public string Description { get; }

    /// <summary>
    /// Gets the lowercase phrases that point to this query in the supported languages.
    /// </summary>
    public IReadOnlyList<string> Keywords { get; }

    /// <summary>
    /// Gets the declared integer parameters and their bounds.
    /// </summary>
    public IReadOnlyDictionary<string, CatalogueParameterRule> Parameters { get; }

    /// <summary>
    /// Runs the read-only query for the active tenant with already-validated integer parameters.
    /// </summary>
    /// <param name="tenantId">The active tenant identifier.</param>
    /// <param name="parameters">The validated integer parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result rows.</returns>
    public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> RunAsync(
        Guid tenantId,
        IReadOnlyDictionary<string, int> parameters,
        CancellationToken cancellationToken);
}
