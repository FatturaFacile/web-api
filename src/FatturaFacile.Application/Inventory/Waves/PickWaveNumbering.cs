// <copyright file="PickWaveNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Numbers the picking waves.
/// </summary>
/// <param name="sequence">The document numbering.</param>
/// <param name="clock">The clock.</param>
public sealed class PickWaveNumbering(IDocumentSequence sequence, IDateTimeProvider clock)
{
    /// <summary>
    /// Gets the next wave number and the moment of the release.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number and the current UTC moment.</returns>
    public async Task<(string Number, DateTime Now)> NextAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var number = (await sequence.NextAsync(DocumentTypes.InventoryPickWave, now.Year, cancellationToken).ConfigureAwait(false)).Number;
        return (number, now);
    }
}
