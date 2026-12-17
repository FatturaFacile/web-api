// <copyright file="LedgerContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Common;

/// <summary>The states, entry types and valuation methods of the order cost ledgers.</summary>
public static class LedgerContract
{
    /// <summary>A ledger without postings.</summary>
    public const string Open = "open";

    /// <summary>A ledger with work in progress.</summary>
    public const string WipActive = "wip_active";

    /// <summary>A settled ledger.</summary>
    public const string SettledClosed = "settled_closed";

    /// <summary>Valuation of the finished goods at standard cost.</summary>
    public const string StandardCost = "standard_cost";

    /// <summary>Valuation of the finished goods at actual cost.</summary>
    public const string ActualCost = "actual_cost";

    /// <summary>Labor time.</summary>
    public const string LaborTime = "labor_time";

    /// <summary>Machine time.</summary>
    public const string MachineTime = "machine_time";

    /// <summary>Absorbed overhead.</summary>
    public const string OverheadAbsorption = "overhead_absorption";

    /// <summary>A recovered by-product.</summary>
    public const string ByProductRecovery = "by_product_recovery";

    /// <summary>A settlement movement out of work in progress.</summary>
    public const string WipSettlement = "wip_settlement";

    /// <summary>A variance posting.</summary>
    public const string VariancePosting = "variance_posting";

    /// <summary>The scope of the variances of a whole order.</summary>
    public const string OrderScope = "order";

    /// <summary>The scope of the variances of a line.</summary>
    public const string LineScope = "line";

    /// <summary>The valuation methods.</summary>
    public static readonly IReadOnlyList<string> ValuationMethods = [ActualCost, StandardCost];

    /// <summary>The entry types that can be posted by hand; material and subcontracting come from the production documents.</summary>
    public static readonly IReadOnlyList<string> ManualEntryTypes = [LaborTime, MachineTime, OverheadAbsorption, ByProductRecovery];

    /// <summary>Rounds an amount to the four decimals of the ledger.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Amount(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a rate to six decimals.</summary>
    /// <param name="value">The rate.</param>
    /// <returns>The rounded rate.</returns>
    public static decimal Rate(decimal value) => Math.Round(value, 6, MidpointRounding.AwayFromZero);
}
