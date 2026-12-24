// <copyright file="TaxF24CreditOffsetter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Offsets the available tax credits against a debit.</summary>
/// <param name="credits">The credits.</param>
/// <param name="store">The delegations, for the tax code catalog.</param>
/// <param name="time">The clock.</param>
public sealed class TaxF24CreditOffsetter(IRepository<TaxCredit> credits, TaxF24Store store, TimeProvider time)
{
    /// <summary>Credit rows that offset the debit of the compiled lines, oldest credit first.</summary>
    /// <param name="remaining">The debit to offset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit rows.</returns>
    internal async Task<List<TaxF24LineInput>> OffsetLinesAsync(decimal remaining, CancellationToken cancellationToken)
    {
        var day = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var available = await credits.ListAsync(
            c => (c.AvailableFrom == null || c.AvailableFrom <= day) && (c.ExpiresOn == null || c.ExpiresOn >= day),
            cancellationToken).ConfigureAwait(false);
        var catalog = await store.CatalogAsync(cancellationToken).ConfigureAwait(false);
        var offsets = new List<TaxF24LineInput>();
        foreach (var credit in available.OrderBy(c => c.CreditYear).ThenBy(c => c.TaxCode, StringComparer.Ordinal))
        {
            var residual = credit.OriginalAmount - credit.UsedAmount;
            if (remaining <= 0m)
            {
                break;
            }

            if (!catalog.TryGetValue(credit.TaxCode, out var entry) || !entry.AllowedCredit || residual <= 0m)
            {
                continue;
            }

            var use = Math.Min(residual, remaining);
            remaining -= use;
            offsets.Add(new TaxF24LineInput
            {
                Section = entry.Section,
                TaxCode = credit.TaxCode,
                ReferenceYear = Text(credit.CreditYear),
                CreditAmount = use,
                Source = "credit",
                SourceId = credit.Id,
                TaxCreditId = credit.Id,
            });
        }

        return offsets;
    }

    private static string Text(int value) => value.ToString(CultureInfo.InvariantCulture);
}
