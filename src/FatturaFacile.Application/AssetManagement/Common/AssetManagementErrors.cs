// <copyright file="AssetManagementErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>The business errors of the asset management module.</summary>
public static class AssetManagementErrors
{
    /// <summary>The asset category does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException CategoryNotFound() =>
        new("asset_management_category_not_found", "The asset category was not found.", parameters: null);

    /// <summary>The asset location does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LocationNotFound() =>
        new("asset_management_location_not_found", "The asset location was not found.", parameters: null);

    /// <summary>The asset does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException AssetNotFound() =>
        new("asset_management_asset_not_found", "The asset was not found.", parameters: null);

    /// <summary>A category was made its own parent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CategoryOwnParent() =>
        new("asset_management_category_own_parent", "parent_id", "A category cannot be its own parent.");

    /// <summary>A location was made its own parent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LocationOwnParent() =>
        new("asset_management_location_own_parent", "parent_id", "A location cannot be its own parent.");

    /// <summary>The purchase document line does not exist in the company.</summary>
    /// <param name="sourceType">The kind of document line.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SourceNotFound(string sourceType) =>
        new(
            "asset_management_source_not_found",
            "source_id",
            "The purchase document line was not found in the active company.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["source_type"] = sourceType });

    /// <summary>The purchase document line is already an asset.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SourceAlreadyRegistered(string assetNumber) =>
        new(
            "asset_management_source_already_registered",
            "source_id",
            $"The purchase document line is already registered as asset [{assetNumber}].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber });

    /// <summary>The salvage value exceeds the cost.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SalvageExceedsCost() =>
        new("asset_management_salvage_exceeds_cost", "salvage_value", "The salvage value cannot exceed the acquisition cost.");

    /// <summary>The asset is locked by an approval workflow.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AssetLocked(string assetNumber) =>
        new(
            "asset_management_asset_locked",
            $"Asset [{assetNumber}] is locked by an active workflow.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber });

    /// <summary>The asset left the books (disposed, sold, retired or closed).</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <param name="status">The status of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AssetClosed(string assetNumber, string status) =>
        new(
            "asset_management_asset_closed",
            $"Asset [{assetNumber}] is disposed or retired (status: {status}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber, ["status"] = status });

    /// <summary>The operation needs a capitalized asset.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <param name="status">The status of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AssetNotCapitalized(string assetNumber, string status) =>
        new(
            "asset_management_asset_not_capitalized",
            $"Asset [{assetNumber}] is not capitalized yet (status: {status}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber, ["status"] = status });

    /// <summary>The asset is capitalized or closed already.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <param name="status">The status of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException AssetAlreadyCapitalized(string assetNumber, string status) =>
        new(
            "asset_management_asset_already_capitalized",
            $"Asset [{assetNumber}] is already capitalized or disposed (status: {status}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber, ["status"] = status });

    /// <summary>Only a capitalized asset can be put in service.</summary>
    /// <param name="status">The status of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NotCommissionable(string status) =>
        new(
            "asset_management_not_commissionable",
            $"Only a capitalized asset can be put in service (status: {status}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The salvage value exceeds the capitalized cost.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SalvageExceedsCapitalizedCost() =>
        new("asset_management_salvage_exceeds_capitalized_cost", "salvage_value", "The salvage value cannot exceed the capitalized cost.");

    /// <summary>The asset has no impairment loss to reverse.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException NoImpairmentToReverse(string assetNumber) =>
        new(
            "asset_management_no_impairment_to_reverse",
            $"Asset [{assetNumber}] has no accumulated impairment loss to reverse.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber });

    /// <summary>The recoverable amount does not exceed the carrying amount.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RecoverableNotAboveCarrying() =>
        new("asset_management_recoverable_not_above_carrying", "recoverable_amount", "The new recoverable amount must exceed the current carrying amount to reverse an impairment.");

    /// <summary>The recoverable amount reaches the carrying amount: there is no impairment loss.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NoImpairmentLoss() =>
        new("asset_management_no_impairment_loss", "fair_value", "The recoverable amount is greater than or equal to the carrying amount: there is no impairment loss.");

    /// <summary>The fair value equals the carrying amount: there is nothing to revalue.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NothingToRevalue() =>
        new("asset_management_nothing_to_revalue", "fair_value", "The fair value equals the carrying amount: there is nothing to revalue.");

    /// <summary>A disposal of the asset waits for approval.</summary>
    /// <param name="assetNumber">The number of the asset.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException DisposalPending(string assetNumber) =>
        new(
            "asset_management_disposal_pending",
            $"A disposal of asset [{assetNumber}] is already waiting for approval.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = assetNumber });

    /// <summary>The sales invoice of the disposal does not exist in the company.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException SalesInvoiceNotFound() =>
        new("asset_management_sales_invoice_not_found", "sales_invoice_id", "Sales invoice not found in the active company.");

    /// <summary>The ledger type of a book is not supported.</summary>
    /// <param name="ledgerType">The ledger type sent.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException UnsupportedLedgerType(string ledgerType) =>
        new(
            "asset_management_unsupported_ledger_type",
            $"Unsupported ledger type [{ledgerType}].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["ledger_type"] = ledgerType });

    /// <summary>The component does not exist on the asset.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ComponentNotFound() =>
        new("asset_management_component_not_found", "The asset component was not found.", parameters: null);

    /// <summary>The cost allocated to the active components would exceed the cost of the asset.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComponentCostExceedsAsset() =>
        new("asset_management_component_cost_exceeds_asset", "cost_allocation", "The cost allocated to the components cannot exceed the cost of the asset.");

    /// <summary>An asset was made a component of itself.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ComponentOfItself() =>
        new("asset_management_component_of_itself", "component_asset_id", "An asset cannot be a component of itself.");

    /// <summary>The component is not active any more.</summary>
    /// <param name="code">The code of the component.</param>
    /// <param name="status">The status of the component.</param>
    /// <returns>The error.</returns>
    public static BusinessRuleViolationException ComponentNotActive(string code, string status) =>
        new(
            "asset_management_component_not_active",
            $"Component [{code}] is already {status}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["status"] = status });

    /// <summary>The reading is lower than the previous reading of the meter.</summary>
    /// <param name="meterCode">The meter.</param>
    /// <param name="latest">The previous reading.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MeterReadingBelowPrevious(string meterCode, string latest) =>
        new(
            "asset_management_meter_reading_below_previous",
            "reading_value",
            $"The reading of meter [{meterCode}] cannot be lower than the previous one ({latest}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["meter"] = meterCode, ["latest"] = latest });

    /// <summary>The maintenance plan does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException MaintenancePlanNotFound() =>
        new("asset_management_maintenance_plan_not_found", "The maintenance plan was not found.", parameters: null);

    /// <summary>The work order does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException WorkOrderNotFound() =>
        new("asset_management_work_order_not_found", "The work order was not found.", parameters: null);

    /// <summary>The plan is inactive or has no asset.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanCannotOpenWorkOrder() =>
        new("asset_management_plan_cannot_open_work_order", "plan", "Only an active plan of a specific asset can open a work order.");

    /// <summary>The plan has an open work order already.</summary>
    /// <param name="number">The number or code.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PlanHasOpenWorkOrder(string number) =>
        new("asset_management_plan_has_open_work_order", "plan", $"Plan [{number}] already has an open work order.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>No work order for a disposed asset.</summary>
    /// <param name="number">The number or code.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MaintenanceAssetClosed(string number) =>
        new("asset_management_maintenance_asset_closed", "asset_id", $"Cannot create a maintenance work order for disposed asset [{number}].", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>Only a scheduled work order can be started.</summary>
    /// <param name="number">The number or code.</param>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WorkOrderNotStartable(string number, string status) =>
        new("asset_management_work_order_not_startable", "status", $"Work order [{number}] cannot be started (status: {status}).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>The work order takes no more parts.</summary>
    /// <param name="number">The number or code.</param>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WorkOrderRefusesParts(string number, string status) =>
        new("asset_management_work_order_refuses_parts", "status", $"Parts cannot be issued to work order [{number}] (status: {status}).", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>The work order is completed or cancelled already.</summary>
    /// <param name="number">The number or code.</param>
    /// <param name="status">The status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WorkOrderClosed(string number, string status) =>
        new("asset_management_work_order_closed", "status", $"Work order [{number}] is already {status}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status });

    /// <summary>An approval locks the work order.</summary>
    /// <param name="number">The number or code.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WorkOrderLocked(string number) =>
        new("asset_management_work_order_locked", "status", $"Work order [{number}] is locked awaiting workflow approval.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>A work order with issued parts cannot be cancelled.</summary>
    /// <param name="number">The number or code.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException WorkOrderHasParts(string number) =>
        new("asset_management_work_order_has_parts", "status", $"Work order [{number}] has issued spare parts: complete it instead.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number });

    /// <summary>Only a capitalized asset takes an upgrade.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MaintenanceNotCapitalizable() =>
        new("asset_management_maintenance_not_capitalizable", "capitalize_as_upgrade", "Only the maintenance of a capitalized asset can be capitalized as an improvement.");

    /// <summary>The depreciation run does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DepreciationRunNotFound() =>
        new("asset_management_depreciation_run_not_found", "The depreciation run was not found.", parameters: null);

    /// <summary>The period was depreciated by an earlier run of the ledger.</summary>
    /// <param name="periodCode">The period.</param>
    /// <param name="ledgerType">The ledger.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DepreciationRunExists(string periodCode, string ledgerType) =>
        new(
            "asset_management_depreciation_run_exists",
            "period_code",
            $"Depreciation run already executed for period [{periodCode}] and ledger [{ledgerType}].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = periodCode, ["ledger"] = ledgerType });

    /// <summary>A run of another period type already covers part of the period.</summary>
    /// <param name="periodType">The type of the other run.</param>
    /// <param name="runPeriod">The period of the other run.</param>
    /// <param name="periodCode">The period asked for.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DepreciationRunOverlaps(string periodType, string runPeriod, string periodCode) =>
        new(
            "asset_management_depreciation_run_overlaps",
            "period_code",
            $"A {periodType} run [{runPeriod}] already covers part of period [{periodCode}].",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["type"] = periodType, ["run"] = runPeriod, ["period"] = periodCode });

    /// <summary>The period code does not match the period type.</summary>
    /// <param name="periodCode">The period code.</param>
    /// <param name="periodType">The period type.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException InvalidDepreciationPeriod(string periodCode, string periodType) =>
        new(
            "asset_management_invalid_depreciation_period",
            "period_code",
            $"The period code [{periodCode}] is not a valid {periodType} period.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["period"] = periodCode, ["type"] = periodType });

    /// <summary>Only the statutory runs are posted to the general ledger.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunNotStatutory() =>
        new("asset_management_run_not_statutory", "ledger_type", "Only statutory (civil) depreciation runs can be posted to the General Ledger.");

    /// <summary>The run is posted already.</summary>
    /// <param name="runNumber">The number of the run.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RunAlreadyPosted(string runNumber) =>
        new(
            "asset_management_run_already_posted",
            "status",
            $"Depreciation run [{runNumber}] is already posted to the General Ledger.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = runNumber });
}
