// <copyright file="CmmsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Cmms.Common;

/// <summary>The errors of the CMMS module.</summary>
public static class CmmsErrors
{
    /// <summary>The asset does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AssetNotFound() => new("cmms_asset_not_found", "Asset not found.", parameters: null);

    /// <summary>The parent asset does not exist.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ParentInvalid() => new("cmms_parent_invalid", "parent_id", "The selected parent asset is invalid.");

    /// <summary>A child must be on a deeper level than its parent.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException LevelInvalid() => new("cmms_asset_level_invalid", "asset_level", "An asset must be on a deeper level than its parent and above its children.");

    /// <summary>An asset cannot be moved below itself.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MoveIntoDescendant() => new("cmms_asset_move_into_descendant", "parent_id", "An asset cannot be moved below itself.");

    /// <summary>Another asset uses the code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CodeExists() => new("cmms_asset_code_exists", "code", "Another asset already uses this code.");

    /// <summary>Another asset uses the barcode.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BarcodeExists() => new("cmms_asset_barcode_exists", "barcode", "Another asset already uses this barcode.");

    /// <summary>An asset with children cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException HasChildren() => new("cmms_asset_has_children", "asset", "The asset has components below it.");

    /// <summary>An asset with maintenance history cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException HasHistory() => new("cmms_asset_has_history", "asset", "The asset has maintenance plans, rules or work orders.");

    /// <summary>An asset kept in the books is removed by the asset register.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InRegister() => new("cmms_asset_in_register", "asset", "The asset is in the fixed asset register: dispose of it there.");

    /// <summary>A reading cannot be in the future.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReadingInFuture() => new("cmms_reading_in_future", "recorded_at", "The reading date is in the future.");

    /// <summary>A counter only grows.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReadingDecreasing() => new("cmms_reading_decreasing", "reading_value", "The reading is lower than the previous one.");

    /// <summary>A telemetry message must name its asset.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException IdentifierRequired() => new("cmms_asset_identifier_required", "asset_id", "Send the asset id, code or barcode.");
}
