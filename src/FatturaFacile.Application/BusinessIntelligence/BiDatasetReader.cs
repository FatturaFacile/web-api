// <copyright file="BiDatasetReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Describes the datasets the caller can read, with the calculated measures defined on them.</summary>
/// <param name="catalog">The semantic catalog.</param>
/// <param name="measures">The calculated measures.</param>
public sealed class BiDatasetReader(SemanticCatalog catalog, IRepository<BiCalculatedMeasure> measures)
{
    /// <summary>Lists the readable datasets.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The datasets.</returns>
    public async Task<IReadOnlyList<BiDatasetDto>> ListAsync(CancellationToken cancellationToken)
    {
        var datasets = await catalog.ReadableAsync(cancellationToken).ConfigureAwait(false);
        var found = await measures.ListAsync(m => m.Id != Guid.Empty, cancellationToken).ConfigureAwait(false);
        return [.. datasets.Select(d => Describe(d, found))];
    }

    /// <summary>Describes one dataset.</summary>
    /// <param name="key">The dataset key.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The dataset.</returns>
    public async Task<BiDatasetDto> GetAsync(string key, CancellationToken cancellationToken)
    {
        var (_, restricted) = await catalog.ReadableAsync(key, cancellationToken).ConfigureAwait(false);
        var localized = await catalog.LocalizeAsync(restricted, locale: null, cancellationToken).ConfigureAwait(false);
        var found = await measures.ListAsync(m => m.Dataset == key, cancellationToken).ConfigureAwait(false);
        return Describe(localized, found);
    }

    private static BiDatasetDto Describe(SemanticDataset dataset, IReadOnlyList<BiCalculatedMeasure> measures)
    {
        var shown = SemanticDatasetDto.From(dataset);
        return new BiDatasetDto(
            shown.Key,
            shown.Label,
            shown.Description,
            shown.Module,
            shown.SupportsPeriod,
            shown.PeriodDimension,
            shown.Dimensions,
            shown.Measures,
            [
                .. measures
                    .Where(m => string.Equals(m.Dataset, dataset.Key, StringComparison.Ordinal) && BiFormulas.IsReadable(m.Formula, dataset))
                    .OrderBy(m => m.Key, StringComparer.Ordinal)
                    .Select(m => new BiDatasetMeasureDto(m.Key, m.Label, m.Unit, m.Formula)),
            ]);
    }
}
