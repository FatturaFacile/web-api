// <copyright file="CrossDockErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// The errors of the cross-dock orders: every code is the key "problems.&lt;code&gt;" of the translations.
/// </summary>
public static class CrossDockErrors
{
    /// <summary>The order does not exist.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException NotFound() => new("wms_cross_dock_not_found", "The cross-dock order does not exist.", parameters: null);

    /// <summary>The order cannot make the step from its status.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException InvalidTransition(string status) =>
        new("wms_cross_dock_invalid_transition", "status", $"The order is {status}: this step is not possible.", Parameters("status", status));

    /// <summary>A door does not belong to the warehouse of the order.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DoorOtherWarehouse(string field) =>
        new("wms_cross_dock_door_other_warehouse", field, "The dock door does not belong to the warehouse of the order.");

    /// <summary>A door does not serve the direction it is used for.</summary>
    /// <param name="field">The field.</param>
    /// <param name="direction">The direction.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DoorDirection(string field, string direction) =>
        new("wms_cross_dock_door_direction", field, $"The dock door does not serve {direction} traffic.", Parameters("direction", direction));

    /// <summary>The same item is listed twice.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DuplicateItem(string field) =>
        new("wms_cross_dock_duplicate_item", field, "Each stock item can appear on one line only.");

    /// <summary>The outbound quantity exceeds the inbound one.</summary>
    /// <param name="field">The field.</param>
    /// <param name="inbound">The inbound quantity.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException OutboundOverInbound(string field, decimal inbound) =>
        new("wms_cross_dock_outbound_over_inbound", field, $"The outbound quantity cannot exceed the inbound {Text(inbound)}.", Parameters("inbound", Text(inbound)));

    /// <summary>A line does not belong to the order.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException LineNotFound(string field) =>
        new("wms_cross_dock_line_not_found", field, "The line does not belong to the order.");

    /// <summary>More arrived than was expected.</summary>
    /// <param name="inbound">The inbound quantity.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ReceivedOverInbound(decimal inbound) =>
        new("wms_cross_dock_received_over_inbound", "lines", $"The received quantity cannot exceed the inbound {Text(inbound)}.", Parameters("inbound", Text(inbound)));

    /// <summary>Less arrived than is already matched.</summary>
    /// <param name="outbound">The matched quantity.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ReceivedBelowOutbound(decimal outbound) =>
        new("wms_cross_dock_received_below_outbound", "lines", $"The received quantity cannot be below the matched {Text(outbound)}.", Parameters("outbound", Text(outbound)));

    /// <summary>More is matched than is available.</summary>
    /// <param name="available">The available quantity.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException OutboundOverAvailable(decimal available) =>
        new("wms_cross_dock_outbound_over_available", "lines", $"The outbound quantity cannot exceed the available {Text(available)}.", Parameters("available", Text(available)));

    /// <summary>Nothing is matched to the outbound side.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException NothingMatched() =>
        new("wms_cross_dock_nothing_matched", "status", "Nothing is matched to the outbound side.");

    /// <summary>The goods must not be loaded together.</summary>
    /// <param name="pairs">The incompatible pairs.</param>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AdrBlocked(string pairs) =>
        new("wms_cross_dock_adr_blocked", "adr", $"These goods cannot be loaded together: {pairs}", Parameters("pairs", pairs));

    private static string Text(decimal value) => value.ToString("0.0000", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Parameters(string name, string value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
