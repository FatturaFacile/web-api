// <copyright file="RtiNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The progressive numbers of the module.</summary>
/// <param name="sequence">The sequence.</param>
/// <param name="clock">Supplies the current time.</param>
public sealed class RtiNumbers(IDocumentSequence sequence, IDateTimeProvider clock)
{
    /// <summary>The next number of a series ("rtm" movements, "rtd" deposits, "rtb" billings, "rtp" pickups).</summary>
    /// <param name="series">The series.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the next document number.</returns>
    public async Task<string> NextAsync(string series, CancellationToken cancellationToken) =>
        (await sequence.NextAsync(series, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false)).Number;
}
