// <copyright file="RoutingCostSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>The standard cost of the lot.</summary>
public sealed record RoutingCostSummaryDto
{
    /// <summary>Gets the total.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the cost per unit.</summary>
    public decimal Unit { get; init; }

    /// <summary>Gets the setup cost.</summary>
    public decimal Setup { get; init; }

    /// <summary>Gets the machine run cost.</summary>
    public decimal MachineRun { get; init; }

    /// <summary>Gets the direct labor cost.</summary>
    public decimal DirectLabor { get; init; }

    /// <summary>Gets the overhead.</summary>
    public decimal Overhead { get; init; }

    /// <summary>Gets the subcontracting cost.</summary>
    public decimal Subcontracting { get; init; }

    /// <summary>Gets the material cost.</summary>
    public decimal Material { get; init; }

    /// <summary>Gets what the overhead is applied on.</summary>
    public string OverheadBasis { get; init; } = "setup minutes + effective run minutes";

    /// <summary>Gets the totals by cost center.</summary>
    public IReadOnlyList<RoutingCostCenterDto> ByCostCenter { get; init; } = [];
}
