// <copyright file="CostingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ManufacturingCosting.Common;

/// <summary>The domain errors of manufacturing costing.</summary>
public static class CostingErrors
{
    /// <summary>The version does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException VersionNotFound() =>
        new("costing_version_not_found", "Rollup version not found.", parameters: null);

    /// <summary>The allocation rule does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RuleNotFound() =>
        new("costing_rule_not_found", "Allocation rule not found.", parameters: null);

    /// <summary>The production order does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException OrderNotFound() =>
        new("costing_order_not_found", "Production order not found.", parameters: null);

    /// <summary>A settled ledger takes no more changes.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException LedgerSettled() =>
        new("costing_ledger_settled", "The cost ledger of the order is already settled.", new Dictionary<string, object?>(StringComparer.Ordinal));

    /// <summary>The order is already settled and closed.</summary>
    /// <param name="order">The order number.</param>
    /// <returns>The exception.</returns>
    public static ConflictException OrderAlreadySettled(string order) =>
        new("costing_order_already_settled", $"Order {order} is already settled and closed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["order"] = order });

    /// <summary>Postings need a released order.</summary>
    /// <param name="status">The order status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OrderNotOpen(string status) =>
        new(
            "costing_order_not_open",
            "request",
            $"The order is {status}: release it before posting to WIP.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only a completed order can be settled.</summary>
    /// <param name="order">The order number.</param>
    /// <param name="status">The order status.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OrderNotCompleted(string order, string status) =>
        new(
            "costing_order_not_completed",
            "request",
            $"Order {order} must be completed before it is settled (status: {status}).",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["order"] = order, ["status"] = status });

    /// <summary>A version that is no longer simulated cannot be changed or deleted.</summary>
    /// <param name="code">The version code.</param>
    /// <returns>The exception.</returns>
    public static ConflictException VersionFrozen(string code) =>
        Conflict("costing_version_frozen", $"Version {code} is frozen and can be neither changed nor deleted.", code);

    /// <summary>Only a frozen version can be archived.</summary>
    /// <param name="code">The version code.</param>
    /// <returns>The exception.</returns>
    public static ConflictException VersionNotFrozen(string code) =>
        Conflict("costing_version_not_frozen", $"Version {code} is not frozen.", code);

    /// <summary>Another version is already the active standard of the period.</summary>
    /// <param name="code">The code of the active version.</param>
    /// <param name="fiscalYear">The fiscal year of the version being frozen.</param>
    /// <returns>The exception.</returns>
    public static ConflictException ActiveVersionExists(string code, int fiscalYear) =>
        new(
            "costing_active_version_exists",
            $"Version {code} is already the active standard for fiscal year {fiscalYear.ToString(CultureInfo.InvariantCulture)} or an overlapping period.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["fiscal_year"] = fiscalYear });

    /// <summary>A version without calculated costs cannot be frozen.</summary>
    /// <param name="code">The version code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException VersionNotCalculated(string code) =>
        new(
            "costing_version_not_calculated",
            "request",
            $"Version {code} has no calculated costs yet.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>A bill of materials contains itself.</summary>
    /// <param name="path">The item codes closing the cycle.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CircularBom(IEnumerable<string> path)
    {
        var text = string.Join(" -> ", path);
        return new(
            "costing_circular_bom",
            "item_ids",
            $"Circular bill of materials: {text}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["path"] = text });
    }

    /// <summary>The exploded tree is too large.</summary>
    /// <param name="max">The limit of nodes.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TreeTooLarge(int max) =>
        new(
            "costing_tree_too_large",
            "item_ids",
            $"The cost tree exceeds the limit of {max.ToString(CultureInfo.InvariantCulture)} nodes.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = max });

    private static ConflictException Conflict(string code, string message, string version) =>
        new(code, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = version });
}
