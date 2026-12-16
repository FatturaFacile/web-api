// <copyright file="CostCenterFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>The figures of a cost center in a period: what it earned, what it spent directly and what the overhead allocation moved in and out of it.</summary>
public sealed record CostCenterFiguresDto
{
    /// <summary>Gets the revenue of the cost center (postings that are not allocations).</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the direct costs (postings that are neither revenue nor allocations).</summary>
    public decimal DirectCosts { get; init; }

    /// <summary>Gets the overhead received from other cost centers.</summary>
    public decimal AllocationsIn { get; init; }

    /// <summary>Gets the overhead sent to other cost centers.</summary>
    public decimal AllocationsOut { get; init; }

    /// <summary>Gets the result: revenue - direct costs - allocations in + allocations out.</summary>
    public decimal NetResult => ControllingMath.Amount(Revenue - DirectCosts - AllocationsIn + AllocationsOut);

    /// <summary>Adds the figures of another cost center.</summary>
    /// <param name="other">The other figures.</param>
    /// <returns>The sum.</returns>
    public CostCenterFiguresDto Plus(CostCenterFiguresDto other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new CostCenterFiguresDto
        {
            Revenue = Revenue + other.Revenue,
            DirectCosts = DirectCosts + other.DirectCosts,
            AllocationsIn = AllocationsIn + other.AllocationsIn,
            AllocationsOut = AllocationsOut + other.AllocationsOut,
        };
    }
}
