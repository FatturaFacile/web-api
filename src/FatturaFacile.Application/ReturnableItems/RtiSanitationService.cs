// <copyright file="RtiSanitationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ReturnableItems;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Compliance of a serialized unit: dispatch blocks, return handling and cleaning cycles.</summary>
/// <param name="clock">Supplies the current time.</param>
public sealed class RtiSanitationService(IDateTimeProvider clock)
{
    /// <summary>Whether the periodic inspection is missing or expired.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="type">The type.</param>
    /// <param name="on">Day the rule is evaluated for.</param>
    /// <returns>True when the periodic inspection the type requires has lapsed on the day.</returns>
    public static bool InspectionOverdue(RtiSerializedUnit unit, RtiContainerType type, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(type);
        return type.RequiresPeriodicInspection && (unit.NextInspectionDueOn is null || unit.NextInspectionDueOn < on);
    }

    /// <summary>Refuses the dispatch of a unit that is not fit for the load.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="type">The type.</param>
    /// <param name="hazardClass">The hazard class.</param>
    /// <param name="allergens">The allergens.</param>
    /// <param name="foodContact">The food contact.</param>
    /// <param name="on">Day the rule is evaluated for.</param>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public static void EnsureDispatchable(RtiSerializedUnit unit, RtiContainerType type, string? hazardClass, IReadOnlyList<string> allergens, bool foodContact, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(type);
        if (RtiVocabulary.BlocksDispatch(unit.Status))
        {
            var key = RtiVocabulary.Among(unit.Status, RtiVocabulary.LostBilled, RtiVocabulary.Scrapped) ? "RETIRED" : unit.Status.ToUpperInvariant();
            throw Blocked(unit, "BLOCKED_" + key, unit.Status);
        }

        if (InspectionOverdue(unit, type, on))
        {
            throw Blocked(unit, "BLOCKED_INSPECTION_EXPIRED", "inspection_overdue");
        }

        if (unit.NextSanitationDueOn < on)
        {
            throw Blocked(unit, "BLOCKED_SANITATION_OVERDUE", "sanitation_overdue");
        }

        if (UseLimitReached(unit, type))
        {
            throw Blocked(unit, "BLOCKED_RETURNED_PENDING_SANITATION", "use_limit_reached");
        }

        var reason = ContaminationPolicy.Incompatibility(unit.LastHazardClass, unit.Allergens(), hazardClass, allergens, foodContact);
        if (reason is not null)
        {
            throw Blocked(unit, "BLOCKED_INCOMPATIBLE_RESIDUE", reason);
        }
    }

    /// <summary>Counts the use of a returned unit and decides where it goes.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="type">The type.</param>
    /// <param name="on">Day the rule is evaluated for.</param>
    /// <param name="quarantine">The quarantine.</param>
    public static void ApplyReturn(RtiSerializedUnit unit, RtiContainerType type, DateOnly on, bool quarantine)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(type);
        unit.TotalCyclesCount++;
        unit.CyclesSinceLastSanitation++;
        var usable = InspectionOverdue(unit, type, on) ? RtiVocabulary.InspectionExpired : RtiVocabulary.AvailableClean;
        var target = type.RequiresSanitationOnReturn || UseLimitReached(unit, type) ? RtiVocabulary.ReturnedPendingSanitation : usable;
        UnitLifecycle.MoveTo(unit, quarantine ? RtiVocabulary.QuarantinedIncompatible : target);
    }

    /// <summary>Applies the outcome of a cycle to its unit.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="type">The type.</param>
    /// <param name="cycle">The cycle.</param>
    /// <param name="passed">The passed.</param>
    /// <param name="validUntil">The valid until.</param>
    public void ApplyOutcome(RtiSerializedUnit unit, RtiContainerType type, RtiSanitationCycle cycle, bool passed, DateOnly? validUntil)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(cycle);
        if (!passed)
        {
            UnitLifecycle.MoveTo(unit, RtiVocabulary.QuarantinedIncompatible);
            return;
        }

        var on = DateOnly.FromDateTime(cycle.CompletedAt ?? clock.UtcNow);
        unit.CyclesSinceLastSanitation = 0;
        unit.LastSanitizedOn = on;
        unit.NextSanitationDueOn = null;
        var residue = ContaminationPolicy.Normalize(unit.LastHazardClass);
        var benign = (residue is null || string.Equals(residue, "FOOD", StringComparison.Ordinal)) && unit.Allergens().Count == 0;
        var clears = RtiVocabulary.Among(cycle.CycleType, RtiVocabulary.ChemicalNeutralization, RtiVocabulary.AllergenDecontamination, RtiVocabulary.HighTempSanitization);
        if (clears || (string.Equals(cycle.CycleType, RtiVocabulary.StandardWash, StringComparison.Ordinal) && benign))
        {
            unit.LastHazardClass = null;
            unit.AllergenFlags = null;
        }

        if (RtiVocabulary.IsInspection(cycle.CycleType))
        {
            var months = type.InspectionIntervalMonths ?? (string.Equals(cycle.CycleType, RtiVocabulary.AdrInspection5Years, StringComparison.Ordinal) ? 60 : 30);
            unit.LastInspectionOn = on;
            unit.NextInspectionDueOn = validUntil ?? on.AddMonths(months);
            cycle.NextInspectionValidUntil = unit.NextInspectionDueOn;
        }

        var released = InspectionOverdue(unit, type, on) ? RtiVocabulary.InspectionExpired : RtiVocabulary.AvailableClean;
        UnitLifecycle.MoveTo(unit, released);
    }

    private static bool UseLimitReached(RtiSerializedUnit unit, RtiContainerType type) =>
        type.MaxUsesBeforeSanitation > 0 && unit.CyclesSinceLastSanitation >= type.MaxUsesBeforeSanitation;

    private static BusinessRuleViolationException Blocked(RtiSerializedUnit unit, string key, string reason) =>
        RtiViolations.Rule(key, ("unit_id", unit.Id), ("serial_number", unit.SerialNumber), ("status", unit.Status), ("reason", reason));
}
