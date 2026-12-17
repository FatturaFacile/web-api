// <copyright file="MrpVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>The codes of the MRP module.</summary>
public static class MrpVocabulary
{
    /// <summary>The code "Pending".</summary>
    public const string Pending = "Pending";

    /// <summary>The code "Running".</summary>
    public const string Running = "Running";

    /// <summary>The code "Completed".</summary>
    public const string Completed = "Completed";

    /// <summary>The code "Failed".</summary>
    public const string Failed = "Failed";

    /// <summary>The code "RegenerativeFull".</summary>
    public const string Regenerative = "RegenerativeFull";

    /// <summary>The code "NetChange".</summary>
    public const string NetChange = "NetChange";

    /// <summary>The code "InfiniteCapacity".</summary>
    public const string Infinite = "InfiniteCapacity";

    /// <summary>The code "FiniteCapacityConstraint".</summary>
    public const string Finite = "FiniteCapacityConstraint";

    /// <summary>The code "BackwardFromDueDate".</summary>
    public const string Backward = "BackwardFromDueDate";

    /// <summary>The code "ForwardFromToday".</summary>
    public const string Forward = "ForwardFromToday";

    /// <summary>The code "Proposed".</summary>
    public const string Proposed = "Proposed";

    /// <summary>The code "Firm".</summary>
    public const string Firm = "Firm";

    /// <summary>The code "Released".</summary>
    public const string Released = "Released";

    /// <summary>The code "Dismissed".</summary>
    public const string Dismissed = "Dismissed";

    /// <summary>The code "PlannedPurchaseRequisition".</summary>
    public const string PurchaseProposal = "PlannedPurchaseRequisition";

    /// <summary>The code "PlannedProductionOrder".</summary>
    public const string ProductionProposal = "PlannedProductionOrder";

    /// <summary>The code "PlannedSubcontractOrder".</summary>
    public const string SubcontractProposal = "PlannedSubcontractOrder";

    /// <summary>The code "RescheduleIn_Expedite".</summary>
    public const string ExpediteProposal = "RescheduleIn_Expedite";

    /// <summary>The code "RescheduleOut_Defer".</summary>
    public const string DeferProposal = "RescheduleOut_Defer";

    /// <summary>The code "CancelExcessOrder".</summary>
    public const string CancelProposal = "CancelExcessOrder";

    /// <summary>The code "firm".</summary>
    public const string ActionFirm = "firm";

    /// <summary>The code "release".</summary>
    public const string ActionRelease = "release";

    /// <summary>The code "dismiss".</summary>
    public const string ActionDismiss = "dismiss";

    /// <summary>The code "LotForLot".</summary>
    public const string LotForLot = "LotForLot";

    /// <summary>The code "MinimumOrderQuantity".</summary>
    public const string MinimumOrderQuantity = "MinimumOrderQuantity";

    /// <summary>The code "OrderMultiple".</summary>
    public const string OrderMultiple = "OrderMultiple";

    /// <summary>The code "EconomicOrderQuantity".</summary>
    public const string EconomicOrderQuantity = "EconomicOrderQuantity";

    /// <summary>The code "FixedDaysOfSupply".</summary>
    public const string FixedDaysOfSupply = "FixedDaysOfSupply";

    /// <summary>The code "mps_line".</summary>
    public const string DemandMpsLine = "mps_line";

    /// <summary>The code "sales_order_line".</summary>
    public const string DemandSalesOrderLine = "sales_order_line";

    /// <summary>The code "safety_stock".</summary>
    public const string DemandSafetyStock = "safety_stock";

    /// <summary>The code "allocated_stock".</summary>
    public const string DemandAllocation = "allocated_stock";

    /// <summary>The code "production_order".</summary>
    public const string DemandProductionOrder = "production_order";

    /// <summary>The code "mrp_proposal".</summary>
    public const string DemandProposal = "mrp_proposal";

    /// <summary>The code "open_purchase_order".</summary>
    public const string SupplyPurchaseOrder = "open_purchase_order";

    /// <summary>The code "open_production_order".</summary>
    public const string SupplyProductionOrder = "open_production_order";

    /// <summary>The code "in_transit".</summary>
    public const string SupplyInTransit = "in_transit";

    /// <summary>The code "Expedite".</summary>
    public const string Expedite = "Expedite";

    /// <summary>The code "Defer".</summary>
    public const string Defer = "Defer";

    /// <summary>The code "PastDueRelease".</summary>
    public const string PastDueRelease = "PastDueRelease";

    /// <summary>The code "BelowSafetyStock".</summary>
    public const string BelowSafetyStock = "BelowSafetyStock";

    /// <summary>The code "CapacityOverload".</summary>
    public const string CapacityOverload = "CapacityOverload";

    /// <summary>The code "HolidayShiftApplied".</summary>
    public const string HolidayShiftApplied = "HolidayShiftApplied";

    /// <summary>The code "CustomsLeadTimeApplied".</summary>
    public const string CustomsLeadTimeApplied = "CustomsLeadTimeApplied";

    /// <summary>The code "LateDelivery".</summary>
    public const string LateDelivery = "LateDelivery";

    /// <summary>The code "ExcessSupply".</summary>
    public const string ExcessSupply = "ExcessSupply";

    /// <summary>Gets the RunStatuses.</summary>
    public static IReadOnlyList<string> RunStatuses { get; } = [Pending, Running, Completed, Failed];

    /// <summary>Gets the RunModes.</summary>
    public static IReadOnlyList<string> RunModes { get; } = [Regenerative, NetChange];

    /// <summary>Gets the CapacityModes.</summary>
    public static IReadOnlyList<string> CapacityModes { get; } = [Infinite, Finite];

    /// <summary>Gets the Directions.</summary>
    public static IReadOnlyList<string> Directions { get; } = [Backward, Forward];

    /// <summary>Gets the ProposalStatuses.</summary>
    public static IReadOnlyList<string> ProposalStatuses { get; } = [Proposed, Firm, Released, Dismissed];

    /// <summary>Gets the ProposalTypes.</summary>
    public static IReadOnlyList<string> ProposalTypes { get; } = [PurchaseProposal, ProductionProposal, SubcontractProposal, ExpediteProposal, DeferProposal, CancelProposal];

    /// <summary>Gets the NewOrderTypes.</summary>
    public static IReadOnlyList<string> NewOrderTypes { get; } = [PurchaseProposal, ProductionProposal, SubcontractProposal];

    /// <summary>Gets the Actions.</summary>
    public static IReadOnlyList<string> Actions { get; } = [ActionFirm, ActionRelease, ActionDismiss];

    /// <summary>Gets the ExceptionCodes.</summary>
    public static IReadOnlyList<string> ExceptionCodes { get; } = [Expedite, Defer, PastDueRelease, BelowSafetyStock, CapacityOverload, HolidayShiftApplied, CustomsLeadTimeApplied, LateDelivery, ExcessSupply];
}
