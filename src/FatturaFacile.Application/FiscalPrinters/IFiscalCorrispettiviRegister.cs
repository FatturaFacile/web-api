// <copyright file="IFiscalCorrispettiviRegister.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Enters the VAT summary of a Z closure in the corrispettivi register.</summary>
public interface IFiscalCorrispettiviRegister
{
    /// <summary>
    /// Adds the rows of a closure, one per day, VAT rate and nature. A row written by another gateway is left as it is. The caller saves.
    /// </summary>
    /// <param name="closure">The closure.</param>
    /// <param name="rows">The VAT summary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row of the highest rate, or null when there is no VAT row.</returns>
    public Task<Guid?> RegisterAsync(DailyCorrispettiviClosure closure, IReadOnlyList<VatBreakdownRow> rows, CancellationToken cancellationToken);
}
