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

    /// <summary>The capitalization at registration is not available in this release.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException CapitalizeNotAvailable() =>
        new("asset_management_capitalize_not_available", "capitalize", "Capitalization at registration is not available yet: register the asset first.");
}
