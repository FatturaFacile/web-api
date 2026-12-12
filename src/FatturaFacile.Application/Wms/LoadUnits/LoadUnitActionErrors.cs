// <copyright file="LoadUnitActionErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// The errors of the operations on load units (Laravel "wms_enterprise.errors"): every code is the key "problems.&lt;code&gt;" of the
/// translations.
/// </summary>
public static class LoadUnitActionErrors
{
    /// <summary>The unit cannot change in its status.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException StatusNotAllowed(string status) =>
        new("wms_load_unit_status_not_allowed", "status", $"The unit is {status}: this operation is not possible.", Parameters("status", status));

    /// <summary>The unit stands in no bin.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException WithoutBin() => new("wms_load_unit_without_bin", "The load unit stands in no bin.");

    /// <summary>The bin holds less unpacked stock than asked.</summary>
    /// <param name="available">The free quantity.</param>
    /// <param name="required">The quantity asked.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException StockNotAvailable(decimal available, decimal required) =>
        new(
            "wms_load_unit_stock_not_available",
            "quantity",
            $"The bin holds {Text(available)} unpacked, {Text(required)} are required.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["available"] = Text(available), ["required"] = Text(required) });

    /// <summary>The loaded unit would weigh more than allowed.</summary>
    /// <param name="max">The maximum weight.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException Overweight(decimal max) =>
        new("wms_load_unit_overweight", "quantity", $"The unit would exceed its maximum weight of {Text(max)} kg.", Parameters("max", Text(max)));

    /// <summary>More is unpacked than the unit holds.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException UnpackExceeds() =>
        new("wms_load_unit_unpack_exceeds", "quantity", "The unit does not hold that quantity of the item.");

    /// <summary>A unit would be nested in itself or in a unit it holds.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NestLoop() => new("wms_load_unit_nest_loop", "A unit cannot be nested in itself or in a unit it holds.");

    /// <summary>The target type cannot hold units.</summary>
    /// <param name="type">The container type.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ParentNotCarrier(string type) =>
        new("wms_load_unit_parent_not_carrier", "target_load_unit_id", $"A {type} cannot hold other units.", Parameters("type", type));

    /// <summary>The two units do not stand in the same bin.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException NestSameBin() => new("wms_load_unit_nest_same_bin", "Both units must stand in the same bin.");

    /// <summary>A nested unit cannot be moved on its own.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static BusinessRuleViolationException MoveNested() => new("wms_load_unit_move_nested", "Unnest the unit before moving it.");

    /// <summary>The scanned barcode is not the one of the source bin.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ScanMismatch() =>
        new("wms_load_unit_scan_mismatch", "scanned_source_barcode", "The scanned barcode is not the bin of the unit.");

    /// <summary>The destination bin cannot take the unit.</summary>
    /// <param name="reason">The reason of the placement guard.</param>
    /// <param name="bin">The bin code.</param>
    /// <param name="max">The limit of the bin, when the reason has one.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException Rejected(string reason, string bin, string max) =>
        new(
            "wms_load_unit_" + reason,
            "destination_bin_id",
            $"The bin {bin} cannot take the unit: {reason}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["bin"] = bin, ["max"] = max });

    /// <summary>Builds the refusal of sealing an empty unit or one in the wrong state.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException SealNeedsContent() =>
        new("wms_load_unit_seal_needs_content", "Only an open or stored unit with content can be sealed.");

    /// <summary>Builds the refusal of merging units of different bins.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException MergeSameBin() => new("wms_load_unit_merge_same_bin", "The units to merge must be in the same bin.");

    private static string Text(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
