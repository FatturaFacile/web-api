// <copyright file="RmaNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Numbers the return authorisations "RMA-yyyy-0001" per company and year (Laravel "ReturnsNumbering").
/// </summary>
/// <param name="rmas">The return authorisations.</param>
public sealed class RmaNumbering(IRepository<Rma> rmas)
{
    /// <summary>The prefix of the number.</summary>
    public const string Prefix = "RMA";

    /// <summary>
    /// Gets the next number of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAsync(int year, CancellationToken cancellationToken) => NextCoreAsync(year, cancellationToken);

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = Prefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await rmas.ListAsync(r => r.RmaNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return ReturnsNumbering.Following(stem, used.Select(r => r.RmaNumber));
    }
}
