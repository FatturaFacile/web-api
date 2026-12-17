// <copyright file="BomEngineeringErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProductionMasterData.Common;

/// <summary>The problems of BOM engineering and engineering changes.</summary>
public static class BomEngineeringErrors
{
    /// <summary>The change does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ChangeNotFound() => new("mfg_eco_not_found", "Engineering change not found.", parameters: null);

    /// <summary>A draft revision cannot be changed by an engineering change.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChangeOnDraft() =>
        new("mfg_eco_draft_bom", "bom_id", "A draft BOM is changed directly: engineering changes apply to released revisions.");

    /// <summary>The change is not in the expected status.</summary>
    /// <param name="number">The change number.</param>
    /// <param name="status">The current status.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChangeStatus(string number, string status, string expected) =>
        new(
            "mfg_eco_status",
            "status",
            $"Engineering change {number} is {status}, not {expected}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["status"] = status, ["expected"] = expected });

    /// <summary>Only a released revision is revised through a change.</summary>
    /// <param name="number">The BOM number.</param>
    /// <param name="revision">The revision.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NotReleased(string number, string revision) =>
        new(
            "mfg_bom_not_released",
            "source_bom_id",
            $"Revision {revision} of BOM {number} is not released.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["revision"] = revision });

    /// <summary>The substitute has another unit of measure.</summary>
    /// <param name="code">The substitute.</param>
    /// <param name="obsolete">The replaced item.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ReplacementUnit(string code, string obsolete) =>
        new(
            "mfg_bom_replace_uom",
            "substitute_item_id",
            $"Substitute {code} has another unit of measure than {obsolete}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["obsolete"] = obsolete });

    /// <summary>The produced item cannot be a co-product.</summary>
    /// <param name="code">The item.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CoProductPrimary(string code) =>
        new(
            "mfg_bom_co_product_primary",
            "co_products",
            $"Item {code} is the primary output of the BOM, not a co-product.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The cost shares exceed the whole.</summary>
    /// <param name="total">The total share.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CoProductShares(decimal total)
    {
        var text = total.ToString("0.00", CultureInfo.InvariantCulture);
        return new(
            "mfg_bom_co_product_shares",
            "co_products",
            $"The cost shares of the co/by-products total {text}%: they cannot exceed 100%.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = text });
    }

    /// <summary>The origin test needs an ex-works price.</summary>
    /// <param name="code">The item.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoExWorksPrice(string code) =>
        new(
            "mfg_bom_no_exw_price",
            "exw_price",
            $"Item {code} has no ex-works price: the origin test needs one.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });
}
