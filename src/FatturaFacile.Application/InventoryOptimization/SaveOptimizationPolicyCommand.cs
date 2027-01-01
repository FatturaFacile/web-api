// <copyright file="SaveOptimizationPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The save optimization policy command.</summary>
public sealed record SaveOptimizationPolicyCommand : ICommand<PolicyDto>, ITransactionalRequest
{
    /// <summary>Gets or initializes the gets or sets the warehouse id.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets or initializes the gets or sets the abc criterion.</summary>
    public string? AbcCriterion { get; init; }

    /// <summary>Gets or initializes the gets or sets the abc a pct.</summary>
    public double? AbcAPct { get; init; }

    /// <summary>Gets or initializes the gets or sets the abc b pct.</summary>
    public double? AbcBPct { get; init; }

    /// <summary>Gets or initializes the gets or sets the abc c pct.</summary>
    public double? AbcCPct { get; init; }

    /// <summary>Gets or initializes the gets or sets the lookback months.</summary>
    public int? LookbackMonths { get; init; }

    /// <summary>Gets or initializes the gets or sets the xyz x max cv.</summary>
    public double? XyzXMaxCv { get; init; }

    /// <summary>Gets or initializes the gets or sets the xyz y max cv.</summary>
    public double? XyzYMaxCv { get; init; }

    /// <summary>Gets or initializes the gets or sets the intermittent zero ratio.</summary>
    public double? IntermittentZeroRatio { get; init; }

    /// <summary>Gets or initializes the gets or sets the croston alpha.</summary>
    public double? CrostonAlpha { get; init; }

    /// <summary>Gets or initializes the gets or sets the service levels.</summary>
    public IReadOnlyDictionary<string, double>? ServiceLevels { get; init; }

    /// <summary>Gets or initializes the gets or sets the excess stock days.</summary>
    public int? ExcessStockDays { get; init; }

    /// <summary>Gets or initializes the gets or sets the ordering cost.</summary>
    public decimal? OrderingCost { get; init; }

    /// <summary>Gets or initializes the gets or sets the holding cost rate pct.</summary>
    public decimal? HoldingCostRatePct { get; init; }

    /// <summary>Gets or initializes the gets or sets the review period days.</summary>
    public int? ReviewPeriodDays { get; init; }

    /// <summary>Gets or initializes the gets or sets the default lead time days.</summary>
    public int? DefaultLeadTimeDays { get; init; }

    /// <summary>Gets or initializes the gets or sets the is active.</summary>
    public bool? IsActive { get; init; }
}
