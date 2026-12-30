// <copyright file="CorrispettiviDayLock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Serialises the issue of commercial documents and the closure of their day, per tenant and day, so no document can commit
/// after its day was added up. It uses the row lock of a counter series held until the end of the transaction.
/// </summary>
/// <param name="sequence">The document series.</param>
public sealed class CorrispettiviDayLock(IDocumentSequence sequence)
{
    /// <summary>Takes the lock; a transaction must be open.</summary>
    /// <param name="day">The business day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AcquireAsync(DateOnly day, CancellationToken cancellationToken) =>
        sequence.NextAsync(string.Create(CultureInfo.InvariantCulture, $"corrispettivi_day_{day:MMdd}"), day.Year, cancellationToken);
}
