// <copyright file="TaxReferenceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Reads the VAT codes and the decision matrix; a row of the company replaces the shared row with the same code or key.</summary>
/// <param name="codes">The codes.</param>
/// <param name="intervals">The rate intervals.</param>
/// <param name="rules">The rules.</param>
public sealed class TaxReferenceReader(IRepository<TaxEngineVatCode> codes, IRepository<TaxEngineVatRateInterval> intervals, IRepository<TaxEngineRule> rules)
{
    /// <summary>Gets the active codes by code string.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public async Task<IReadOnlyDictionary<string, TaxCodeData>> CodesAsync(CancellationToken cancellationToken)
    {
        var rows = await codes.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        var allIntervals = await intervals.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var byCode = allIntervals.ToLookup(i => i.VatCodeId);
        var result = new Dictionary<string, TaxCodeData>(StringComparer.Ordinal);
        foreach (var row in rows.OrderBy(c => c.TenantId is not null))
        {
            result[row.Code] = new TaxCodeData(
                row.Code,
                row.Country,
                row.Category,
                row.SortOrder,
                TaxTexts.Map(row.Names),
                TaxTexts.Map(row.Wordings),
                [.. byCode[row.Id].OrderBy(i => i.ValidFrom)]);
        }

        return result;
    }

    /// <summary>Gets the active rules in evaluation order.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    public async Task<IReadOnlyList<TaxEngineRule>> RulesAsync(CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var byKey = new Dictionary<string, TaxEngineRule>(StringComparer.Ordinal);
        foreach (var row in rows.OrderBy(r => r.TenantId is not null))
        {
            byKey[row.Key] = row;
        }

        return [.. byKey.Values.Where(r => r.IsActive).OrderBy(r => r.Priority).ThenBy(r => r.Key, StringComparer.Ordinal)];
    }
}
