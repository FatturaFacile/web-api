// <copyright file="NoticeNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Numbers the notices "DC-yyyy-nnnnnn", one sequence per year and company. Scoped: it reads the last number once per request.</summary>
/// <param name="notices">The notices.</param>
public sealed class NoticeNumbering(IRepository<DunningNotice> notices)
{
    private readonly Dictionary<int, int> _last = [];

    /// <summary>Takes the next number of a year.</summary>
    /// <param name="year">The year of issue.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextAsync(int year, CancellationToken cancellationToken)
    {
        var prefix = "DC-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        if (!_last.TryGetValue(year, out var last))
        {
            last = await LastOfAsync(prefix, cancellationToken).ConfigureAwait(false);
        }

        last++;
        _last[year] = last;
        return prefix + last.ToString("D6", CultureInfo.InvariantCulture);
    }

    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1310:Specify StringComparison for correctness", Justification = "The expression is translated to SQL by EF Core.")]
    private async Task<int> LastOfAsync(string prefix, CancellationToken cancellationToken)
    {
        var existing = await notices.ListAsync(n => n.Number.StartsWith(prefix), cancellationToken).ConfigureAwait(false);
        return existing
            .Select(n => int.TryParse(n.Number.AsSpan(prefix.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var sequence) ? sequence : 0)
            .DefaultIfEmpty(0)
            .Max();
    }
}
