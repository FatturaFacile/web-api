// <copyright file="ConsumptionPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ConsignmentStock;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The planned consumption.
/// </summary>
/// <param name="Lines">The lines.</param>
/// <param name="Allocations">The allocations to the delivery notes.</param>
public sealed record ConsumptionPlan(IReadOnlyList<ConsignmentConsumptionLineDto> Lines, IReadOnlyList<LotAllocation> Allocations)
{
    /// <summary>Gets the net total.</summary>
    public decimal Net => Allocations.Sum(a => a.NetAmount);

    /// <summary>Gets the gross total.</summary>
    public decimal Gross => Math.Round(Allocations.Sum(a => a.NetAmount * (1m + (a.TaxRate / 100m))), 2, MidpointRounding.AwayFromZero);
}
