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
}
