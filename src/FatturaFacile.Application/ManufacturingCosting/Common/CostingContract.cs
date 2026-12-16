// <copyright file="CostingContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Common;

/// <summary>The closed lists of values and the reference parameters of manufacturing costing.</summary>
public static class CostingContract
{
    /// <summary>The status of a version that can be recalculated and deleted.</summary>
    public const string Simulated = "simulated";

    /// <summary>The status of the active standard.</summary>
    public const string FrozenActive = "frozen_active";

    /// <summary>The status of a former active standard.</summary>
    public const string Archived = "archived";

    /// <summary>The output type of the main product.</summary>
    public const string MainProduct = "main_product";

    /// <summary>The output type of a co-product.</summary>
    public const string CoProduct = "co_product";

    /// <summary>The output type of a by-product.</summary>
    public const string ByProduct = "by_product";

    /// <summary>Allocation by relative sales value.</summary>
    public const string RelativeSalesValue = "relative_sales_value";

    /// <summary>Allocation by net realizable value.</summary>
    public const string NetRealizableValue = "net_realizable_value";

    /// <summary>Allocation by physical quantity.</summary>
    public const string PhysicalQuantity = "physical_quantity";

    /// <summary>Allocation by fixed percentage.</summary>
    public const string FixedPercentage = "fixed_percentage";

    /// <summary>The node type of an item of the cost tree.</summary>
    public const string ItemNode = "item";

    /// <summary>The node type of a routing operation of the cost tree.</summary>
    public const string OperationNode = "operation";

    /// <summary>The share of general, administrative and commercial expenses, tracked apart and never part of inventory (assumption to confirm).</summary>
    public const decimal ExcludedNonProductionRate = 0.08m;

    /// <summary>The maximum number of tree nodes of one root item.</summary>
    public const int MaxTreeNodes = 20000;

    /// <summary>The statuses of a version.</summary>
    public static readonly IReadOnlyList<string> Statuses = [Simulated, FrozenActive, Archived];

    /// <summary>The statutory valuation standards.</summary>
    public static readonly IReadOnlyList<string> ValuationStandards = ["swiss_co_fer17", "italian_oic13_tuir"];

    /// <summary>The output types.</summary>
    public static readonly IReadOnlyList<string> ProductTypes = [MainProduct, CoProduct, ByProduct];

    /// <summary>The allocation methods.</summary>
    public static readonly IReadOnlyList<string> AllocationMethods = [RelativeSalesValue, NetRealizableValue, PhysicalQuantity, FixedPercentage];
}
