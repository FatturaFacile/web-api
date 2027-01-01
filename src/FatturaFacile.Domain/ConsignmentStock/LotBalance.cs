// <copyright file="LotBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// What is open on a lot position.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="ProductId">The product.</param>
/// <param name="DeliveryDate">The delivery date.</param>
/// <param name="RemainingQuantity">The open quantity.</param>
/// <param name="UnitPrice">The price agreed at delivery.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="DdtNumber">The delivery note number.</param>
/// <param name="DdtDate">The delivery note date.</param>
/// <param name="BatchOrSerialNumber">The batch or serial number.</param>
public sealed record LotBalance(
    Guid LotId,
    Guid ProductId,
    DateOnly DeliveryDate,
    decimal RemainingQuantity,
    decimal UnitPrice,
    decimal TaxRate,
    string? DdtNumber,
    DateOnly? DdtDate,
    string? BatchOrSerialNumber);
