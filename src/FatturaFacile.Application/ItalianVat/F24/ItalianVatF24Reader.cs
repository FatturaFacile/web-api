// <copyright file="ItalianVatF24Reader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Reads the F24 payments of a year by month and tax code.
/// </summary>
/// <param name="payments">The payment repository.</param>
public sealed class ItalianVatF24Reader(IRepository<ItalianVatF24Payment> payments)
{
    /// <summary>Lists the payments.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments (not tracked).</returns>
    public async Task<IReadOnlyList<ItalianVatF24Payment>> ListAsync(int year, CancellationToken cancellationToken)
    {
        var rows = await payments.ListAsync(p => p.Year == year, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(p => p.Month).ThenBy(p => p.TaxCode, StringComparer.Ordinal)];
    }
}
