// <copyright file="ISemanticSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>
/// Reads the rows of one dataset through the repositories, so the tenant, company and soft delete filters always apply.
/// A row holds one value for every dimension key and measure key of the dataset.
/// </summary>
public interface ISemanticSource
{
    /// <summary>Gets the dataset.</summary>
    public SemanticDataset Dataset { get; }

    /// <summary>Reads the rows.</summary>
    /// <param name="window">The days of the period dimension; <see langword="null"/> for everything.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken);
}
