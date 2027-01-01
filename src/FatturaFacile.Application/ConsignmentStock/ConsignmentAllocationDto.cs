// <copyright file="ConsignmentAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The quantity taken from a lot position.
/// </summary>
/// <param name="LotPositionId">The lot.</param>
/// <param name="ProductId">The product.</param>
/// <param name="DdtNumber">The delivery note number.</param>
/// <param name="DdtDate">The delivery note date.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The price.</param>
/// <param name="TaxRate">The tax rate.</param>
/// <param name="BatchOrSerialNumber">The batch or serial number.</param>
public sealed record ConsignmentAllocationDto(
    Guid LotPositionId,
    Guid ProductId,
    string? DdtNumber,
    DateOnly? DdtDate,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    string? BatchOrSerialNumber)
{
    /// <summary>Maps an allocation.</summary>
    /// <param name="allocation">The allocation.</param>
    /// <returns>The DTO.</returns>
    public static ConsignmentAllocationDto From(LotAllocation allocation)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        return new(
            allocation.LotPositionId,
            allocation.ProductId,
            allocation.DdtNumber,
            allocation.DdtDate,
            allocation.Quantity,
            allocation.UnitPrice,
            allocation.TaxRate,
            allocation.BatchOrSerialNumber);
    }
}
