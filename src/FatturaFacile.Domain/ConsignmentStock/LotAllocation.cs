// <copyright file="LotAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// The quantity of a lot position taken by a consumption or a return, with the references of the original delivery note.
/// </summary>
/// <param name="LotPositionId">The lot.</param>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price agreed at delivery.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="DdtNumber">The delivery note number.</param>
/// <param name="DdtDate">The delivery note date.</param>
/// <param name="BatchOrSerialNumber">The batch or serial number.</param>
public sealed record LotAllocation(
    Guid LotPositionId,
    Guid ProductId,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    string? DdtNumber,
    DateOnly? DdtDate,
    string? BatchOrSerialNumber)
{
    /// <summary>Gets the net amount.</summary>
    public decimal NetAmount => Math.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
}
