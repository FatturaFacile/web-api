// <copyright file="TravelNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>Progressive trip numbers per company and year (TR-2027-0001), taken inside the transaction of the create command.</summary>
/// <param name="trips">The trips.</param>
/// <param name="queries">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class TravelNumbers(IRepository<TravelTrip> trips, IQueryExecutor queries, TimeProvider clock)
{
    private const int SequenceDigits = 4;

    /// <summary>Gets the next number of the current year.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public async Task<string> NextAsync(CancellationToken cancellationToken)
    {
        var year = clock.GetUtcNow().Year.ToString(CultureInfo.InvariantCulture);
        var prefix = $"TR-{year}-";
        var query = trips.Query().Where(t => t.Number.StartsWith(prefix)).Select(t => t.Number);
        var numbers = await queries.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        var last = numbers.Select(Sequence).DefaultIfEmpty(0).Max();
        return prefix + (last + 1).ToString(CultureInfo.InvariantCulture).PadLeft(SequenceDigits, '0');
    }

    private static int Sequence(string number)
    {
        var span = number.AsSpan();
        return int.TryParse(span[(span.LastIndexOf('-') + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var sequence) ? sequence : 0;
    }
}
