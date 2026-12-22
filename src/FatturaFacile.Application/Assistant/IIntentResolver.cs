// <copyright file="IIntentResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Assistant;

/// <summary>
/// Resolves a natural-language question to a catalogue query key and raw parameters.
/// </summary>
public interface IIntentResolver
{
    /// <summary>
    /// Gets the driver or resolver name recorded in the question log.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Resolves the intent of a question against the available catalogue queries.
    /// </summary>
    /// <param name="tenantId">The active tenant identifier.</param>
    /// <param name="question">The natural-language question.</param>
    /// <param name="queries">The full catalogue of queries.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved intent, or <see langword="null"/> when no query matched.</returns>
    public Task<ResolvedIntent?> ResolveAsync(
        Guid tenantId,
        string question,
        IReadOnlyList<ICatalogueQuery> queries,
        CancellationToken cancellationToken);
}
