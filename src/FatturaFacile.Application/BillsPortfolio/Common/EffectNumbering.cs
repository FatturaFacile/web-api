// <copyright file="EffectNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The protocol numbers of the effects, "EF-year-000001" by issue year.
/// </summary>
/// <param name="effects">The effects.</param>
public sealed class EffectNumbering(IRepository<PortfolioEffect> effects)
{
    /// <summary>Gets the next protocol number. A concurrent use of the same number fails on the unique index.</summary>
    /// <param name="year">The issue year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The protocol number.</returns>
    public async Task<string> NextAsync(int year, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var count = await effects.CountAsync(e => e.IssueDate >= first && e.IssueDate <= last, cancellationToken).ConfigureAwait(false);
        return string.Create(CultureInfo.InvariantCulture, $"EF-{year}-{count + 1:D6}");
    }
}
