// <copyright file="UnitLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>The allowed status changes of a serialized unit.</summary>
public static class UnitLifecycle
{
    private static readonly Dictionary<string, string[]> Allowed = new(StringComparer.Ordinal)
    {
        [RtiVocabulary.AvailableClean] = [RtiVocabulary.InUseInHouse, RtiVocabulary.AtCustomer, RtiVocabulary.AtSupplier, RtiVocabulary.Maintenance, RtiVocabulary.InspectionExpired, RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.Scrapped],
        [RtiVocabulary.InUseInHouse] = [RtiVocabulary.AvailableClean, RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.AtCustomer, RtiVocabulary.AtSupplier, RtiVocabulary.Maintenance, RtiVocabulary.Scrapped],
        [RtiVocabulary.AtCustomer] = [RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.AvailableClean, RtiVocabulary.LostBilled, RtiVocabulary.QuarantinedIncompatible, RtiVocabulary.InspectionExpired, RtiVocabulary.AtSupplier],
        [RtiVocabulary.AtSupplier] = [RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.AvailableClean, RtiVocabulary.LostBilled, RtiVocabulary.QuarantinedIncompatible, RtiVocabulary.InspectionExpired, RtiVocabulary.AtCustomer],
        [RtiVocabulary.ReturnedPendingSanitation] = [RtiVocabulary.InSanitation, RtiVocabulary.AvailableClean, RtiVocabulary.QuarantinedIncompatible, RtiVocabulary.InspectionExpired, RtiVocabulary.Maintenance, RtiVocabulary.Scrapped],
        [RtiVocabulary.InSanitation] = [RtiVocabulary.AvailableClean, RtiVocabulary.QuarantinedIncompatible, RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.InspectionExpired, RtiVocabulary.Scrapped],
        [RtiVocabulary.QuarantinedIncompatible] = [RtiVocabulary.InSanitation, RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.Maintenance, RtiVocabulary.Scrapped],
        [RtiVocabulary.InspectionExpired] = [RtiVocabulary.InSanitation, RtiVocabulary.AvailableClean, RtiVocabulary.Maintenance, RtiVocabulary.Scrapped],
        [RtiVocabulary.Maintenance] = [RtiVocabulary.AvailableClean, RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.InspectionExpired, RtiVocabulary.Scrapped],
        [RtiVocabulary.LostBilled] = [RtiVocabulary.ReturnedPendingSanitation, RtiVocabulary.Scrapped],
        [RtiVocabulary.Scrapped] = [],
    };

    /// <summary>Whether the change is allowed.</summary>
    /// <param name="from">Earliest date included.</param>
    /// <param name="to">Latest date included.</param>
    /// <returns>True when a unit may move from the first status to the second.</returns>
    public static bool CanTransition(string from, string to) =>
        string.Equals(from, to, StringComparison.Ordinal) || (Allowed.TryGetValue(from ?? string.Empty, out var next) && next.Contains(to, StringComparer.Ordinal));

    /// <summary>Moves a unit, refusing a forbidden change.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="target">The target.</param>
    /// <exception cref="BusinessRuleViolationException">Thrown when the operation is refused.</exception>
    public static void MoveTo(RtiSerializedUnit unit, string target)
    {
        ArgumentNullException.ThrowIfNull(unit);
        if (!CanTransition(unit.Status, target))
        {
            throw RtiViolations.Rule("INVALID_UNIT_TRANSITION", ("serial_number", unit.SerialNumber), ("from", unit.Status), ("to", target));
        }

        unit.Status = target;
    }
}
