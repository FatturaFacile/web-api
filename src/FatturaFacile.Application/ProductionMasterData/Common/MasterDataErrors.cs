// <copyright file="MasterDataErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProductionMasterData.Common;

/// <summary>The errors of the production master data.</summary>
public static class MasterDataErrors
{
    /// <summary>The item does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ItemNotFound() => new("mfg_item_not_found", "Manufacturing item not found.", parameters: null);

    /// <summary>The bill of materials does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException BomNotFound() => new("mfg_bom_not_found", "Bill of materials not found.", parameters: null);

    /// <summary>The work center does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WorkCenterNotFound() => new("mfg_work_center_not_found", "Work center not found.", parameters: null);

    /// <summary>The working calendar does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CalendarNotFound() => new("mfg_working_calendar_not_found", "Working calendar not found.", parameters: null);

    /// <summary>A work center uses the calendar.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException CalendarInUse() => new("mfg_working_calendar_in_use", "The calendar is used by a work center.");

    /// <summary>The machine does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException MachineNotFound() => new("mfg_machine_not_found", "Machine not found.", parameters: null);

    /// <summary>A routing operation prefers the machine.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException MachineInUse() => new("mfg_machine_in_use", "The machine is used by a routing operation.");

    /// <summary>The machine sends no telemetry.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException MachineWithoutTelemetry() =>
        new("mfg_machine_without_telemetry", "machine", "The machine is not enabled for Industria 4.0 / Transizione 5.0 telemetry.");

    /// <summary>The endpoint key is wrong.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TelemetryKeyMismatch() =>
        new("mfg_telemetry_key", "telemetry_endpoint_key", "The telemetry endpoint key does not match.");

    /// <summary>Only drafts can be changed or released.</summary>
    /// <param name="number">The bill number.</param>
    /// <param name="revision">The revision.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomNotDraft(string number, string revision) =>
        Bom("mfg_bom_not_draft", "status", $"Revision {revision} of BOM {number} is not a draft.", number, revision);

    /// <summary>The revision label is taken.</summary>
    /// <param name="field">The offending field.</param>
    /// <param name="number">The bill number.</param>
    /// <param name="revision">The revision.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomRevisionExists(string field, string number, string revision) =>
        Bom("mfg_bom_revision_exists", field, $"BOM {number} already has revision {revision}.", number, revision);

    /// <summary>A later revision is already effective.</summary>
    /// <param name="number">The bill number.</param>
    /// <param name="revision">The revision.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomLaterEffective(string number, string revision) =>
        Bom("mfg_bom_later_effective", "effective_from", $"Revision {revision} of BOM {number} is already effective: choose a later effective date.", number, revision);

    /// <summary>A locked revision can be neither revised nor released.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException BomLocked() => new("mfg_bom_locked", "The revision is locked.");

    /// <summary>A bill without components cannot be released or saved.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomWithoutComponents() =>
        new("mfg_bom_without_components", "components", "A BOM needs at least one component.");

    /// <summary>A component change does not fit the bill.</summary>
    /// <param name="action">The change.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomComponentChange(string action) =>
        new(
            "mfg_bom_component_change",
            "components",
            $"The component cannot be changed with the action {action}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["action"] = action });

    /// <summary>The structure contains itself.</summary>
    /// <param name="path">The item codes of the cycle.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomCircular(IEnumerable<string> path)
    {
        var text = string.Join(" > ", path);
        return new(
            "mfg_bom_circular",
            "components",
            $"Circular BOM reference: {text}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["path"] = text });
    }

    /// <summary>The structure is too deep.</summary>
    /// <param name="max">The maximum depth.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomTooDeep(int max) =>
        new(
            "mfg_bom_too_deep",
            "components",
            $"The BOM structure is deeper than {max.ToString(CultureInfo.InvariantCulture)} levels.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = max });

    /// <summary>A substitute does not fit the component.</summary>
    /// <param name="code">The substitute code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomSubstitute(string code) =>
        new(
            "mfg_bom_substitute",
            "components",
            $"Item {code} cannot be a substitute: it must differ from the component and the produced item and share the unit of measure.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The parent would close a loop.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkCenterCircular() =>
        new("mfg_work_center_circular", "parent_work_center_id", "The parent would make the work center hierarchy circular.");

    /// <summary>The alternate list is not allowed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WorkCenterAlternate() =>
        new("mfg_work_center_alternate", "alternate_work_center_ids", "A work center cannot be its own alternate, directly or mutually.");

    /// <summary>The routing is unknown.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RoutingNotFound() => new("mfg_routing_not_found", "Routing not found.", parameters: null);

    /// <summary>The revision label is taken.</summary>
    /// <param name="number">The routing number.</param>
    /// <param name="revision">The label.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingRevisionExists(string number, string revision) =>
        Bom("mfg_routing_revision_exists", "revision", $"Routing {number} already has revision {revision}.", number, revision);

    /// <summary>The sequences do not ascend.</summary>
    /// <param name="given">The sequence.</param>
    /// <param name="previous">The one before.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingSequence(int given, int previous) =>
        new(
            "mfg_routing_sequence",
            "operations",
            $"Operation sequences must ascend: {given.ToString(CultureInfo.InvariantCulture)} follows {previous.ToString(CultureInfo.InvariantCulture)}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["given"] = given, ["previous"] = previous });

    /// <summary>A subcontracted operation has no cost.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingSubcontractCost() =>
        new("mfg_routing_subcontract_cost", "operations", "A subcontracted operation needs its unit cost.");

    /// <summary>Lines are linked without a bill.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingWithoutBom() =>
        new("mfg_routing_without_bom", "operations", "Components can be linked only when the routing has a BOM.");

    /// <summary>A linked line is of another bill.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingForeignComponent() =>
        new("mfg_routing_foreign_component", "operations", "A linked component does not belong to the BOM of the routing.");

    /// <summary>The last day is before the first.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingPeriod() =>
        new("mfg_routing_period", "effective_to", "The end date must not precede the start date.");

    /// <summary>There is nothing to calculate.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RoutingWithoutOperations() =>
        new("mfg_routing_without_operations", "operations", "The routing has no operations.");

    /// <summary>The work center cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException WorkCenterInUse() =>
        new("mfg_work_center_in_use", "The work center has sub work centers, machines or routing operations.");

    private static FieldRuleViolationException Bom(string code, string field, string message, string number, string revision) =>
        new(code, field, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = number, ["revision"] = revision });
}
