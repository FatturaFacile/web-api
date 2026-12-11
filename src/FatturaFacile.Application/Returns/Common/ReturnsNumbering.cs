// <copyright file="ReturnsNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Common;

/// <summary>
/// Gives the numbers of the customer returns (Laravel "ReturnsNumbering"): "CRMA-2026-0001", one sequence per company and year.
/// The unique index of the number refuses two requests that get the same one.
/// </summary>
/// <param name="returns">The customer returns.</param>
public sealed class ReturnsNumbering(IRepository<CustomerReturn> returns)
{
    /// <summary>The prefix of a customer return number.</summary>
    public const string CustomerReturnPrefix = "CRMA";

    private const int Digits = 4;

    /// <summary>
    /// Computes the number that follows the last one of a sequence.
    /// </summary>
    /// <param name="stem">The start of every number of the sequence ("CRMA-2026-").</param>
    /// <param name="used">The numbers already given.</param>
    /// <returns>The next number.</returns>
    public static string Following(string stem, IEnumerable<string> used)
    {
        ArgumentNullException.ThrowIfNull(stem);
        ArgumentNullException.ThrowIfNull(used);
        var last = used.Order(StringComparer.Ordinal).LastOrDefault();
        var next = last is not null && int.TryParse(last.AsSpan(stem.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number + 1 : 1;
        return stem + next.ToString(CultureInfo.InvariantCulture).PadLeft(Digits, '0');
    }

    /// <summary>
    /// Gets the number of the next customer return of the year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAsync(int year, CancellationToken cancellationToken) => NextCoreAsync(year, cancellationToken);

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = CustomerReturnPrefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await returns.ListAsync(r => r.RmaNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return Following(stem, used.Select(r => r.RmaNumber));
    }
}
