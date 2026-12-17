// <copyright file="ShopFloorErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ShopFloor;

/// <summary>The failures of the MES operator board and the shop floor job cards.</summary>
public static class ShopFloorErrors
{
    /// <summary>The MES phase does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException PhaseNotFound() => new("mfg_mes_phase_not_found", "MES phase not found.", parameters: null);

    /// <summary>The job card does not exist.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException JobCardNotFound() => new("mfg_job_card_not_found", "Job card not found.", parameters: null);

    /// <summary>The phase status does not allow the action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ActionNotAllowed(string action, string status) =>
        new("mfg_mes_action_not_allowed", "status", $"Action {action} is not allowed while the phase is {status}.", Values(("action", action), ("status", status)));

    /// <summary>The phase changed meanwhile.</summary>
    /// <param name="version">The version.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException VersionConflict(int version) =>
        new("mfg_mes_version_conflict", "version", $"The phase changed meanwhile (version {version.ToString(CultureInfo.InvariantCulture)}): reload it.", Values(("version", version)));

    /// <summary>The action is older than the last event of the phase.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException BeforeLastEvent() =>
        new("mfg_mes_before_last_event", "occurred_at", "The action happened before the last recorded event of the phase.");

    /// <summary>The operator works another phase.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException OperatorBusy() =>
        new("mfg_mes_operator_busy", "operator_id", "The operator is already working another phase: suspend it first.");

    /// <summary>The phase already runs in the mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException SameMode(string mode) =>
        new("mfg_mes_same_mode", "machine_mode", $"The phase already runs {mode}.", Values(("mode", mode)));

    /// <summary>The idempotency key belongs to another command.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException KeyReused() =>
        new("mfg_mes_key_reused", "idempotency_key", "The idempotency key was already used by another command.");

    /// <summary>The operation takes no phase or job card.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException OperationUnavailable(int sequence) =>
        new("mfg_mes_operation_unavailable", "production_order_operation_id", $"Operation {sequence.ToString(CultureInfo.InvariantCulture)} is completed or subcontracted.", Values(("sequence", sequence)));

    /// <summary>The operation has an active job card.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException ActiveJobCard(int sequence) =>
        new("mfg_mes_active_job_card", "production_order_operation_id", $"Operation {sequence.ToString(CultureInfo.InvariantCulture)} has an active job card: complete it first.", Values(("sequence", sequence)));

    /// <summary>The operation has an open MES phase.</summary>
    /// <param name="sequence">The sequence.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException OpenPhase(int sequence) =>
        new("mfg_job_card_open_phase", "production_order_operation_id", $"Operation {sequence.ToString(CultureInfo.InvariantCulture)} is worked on the MES board: close its phase first.", Values(("sequence", sequence)));

    /// <summary>The item is not a component of the order.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NotComponent() =>
        new("mfg_mes_not_component", "mfg_item_id", "The item is not a component of this production order.");

    /// <summary>The consumption exceeds the requirement.</summary>
    /// <param name="open">The open.</param>
    /// <param name="code">The code.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException OverConsumption(string open, string code) =>
        new("mfg_mes_over_consumption", "quantity", $"The order requires only {open} more of {code}: confirm the over-consumption.", Values(("open", open), ("code", code)));

    /// <summary>The lot number is malformed.</summary>
    /// <param name="lot">The lot.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException LotInvalid(string lot) =>
        new("mfg_mes_lot_invalid", "lot_code", $"{lot} is not a valid lot number.", Values(("lot", lot)));

    /// <summary>The component is not lot-tracked.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException LotNotTracked(string code) =>
        new("mfg_mes_lot_not_tracked", "lot_code", $"Item {code} is not lot-tracked.", Values(("code", code)));

    /// <summary>The component is lot-tracked.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException LotRequired(string code) =>
        new("mfg_mes_lot_required", "lot_code", $"Item {code} is lot-tracked: scan or enter its lot.", Values(("code", code)));

    /// <summary>The lot does not exist.</summary>
    /// <param name="lot">The lot.</param>
    /// <param name="code">The code.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException LotUnknown(string lot, string code) =>
        new("mfg_mes_lot_unknown", "lot_code", $"Lot {lot} does not exist for item {code}.", Values(("lot", lot), ("code", code)));

    /// <summary>The lot is quarantined.</summary>
    /// <param name="lot">The lot.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException LotQuarantined(string lot) =>
        new("mfg_mes_lot_quarantined", "lot_code", $"Lot {lot} is quarantined.", Values(("lot", lot)));

    /// <summary>The job card is not active.</summary>
    /// <param name="number">The number.</param>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException JobCardStatus(string number, string status) =>
        new("mfg_job_card_status", "status", $"Job card {number} is {status}.", Values(("number", number), ("status", status)));

    private static Dictionary<string, object?> Values(params (string Name, object? Value)[] pairs) =>
        pairs.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
