// <copyright file="RmaEngineNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Common;

/// <summary>
/// Gives the next number of an RMA of the engine (Laravel "RmaNumberGenerator"): "RMA-2026-00001", one sequence per company and year.
/// The numbers of the simple return authorisations of the returns module live in their own table and sequence.
/// </summary>
/// <param name="rmas">The RMA authorisations of the engine.</param>
public sealed class RmaEngineNumbering(IRepository<RmaAuthorization> rmas)
{
    /// <summary>The prefix of the numbers.</summary>
    public const string Prefix = "RMA";

    private const int Digits = 5;

    /// <summary>
    /// Gets the number that follows the last one of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next number.</returns>
    public Task<string> NextAsync(int year, CancellationToken cancellationToken) => NextCoreAsync(year, cancellationToken);

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = Prefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await rmas.ListAsync(r => r.RmaNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        var last = used.Select(r => r.RmaNumber).Order(StringComparer.Ordinal).LastOrDefault();
        var next = last is not null && int.TryParse(last.AsSpan(stem.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return stem + next.ToString(CultureInfo.InvariantCulture).PadLeft(Digits, '0');
    }
}
