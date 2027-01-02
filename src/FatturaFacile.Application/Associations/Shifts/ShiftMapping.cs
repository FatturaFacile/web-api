// <copyright file="ShiftMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Maps shifts and computes their coverage.</summary>
public static class ShiftMapping
{
    /// <summary>Maps a shift.</summary>
    /// <param name="shift">The shift.</param>
    /// <returns>The data transfer object.</returns>
    public static ShiftDto ToDto(AssociationShift shift)
    {
        ArgumentNullException.ThrowIfNull(shift);
        return new ShiftDto(
            shift.Id,
            shift.Title,
            shift.Service,
            shift.Location,
            DateTime.SpecifyKind(shift.StartsAt, DateTimeKind.Utc),
            DateTime.SpecifyKind(shift.EndsAt, DateTimeKind.Utc),
            shift.RequiredVolunteers,
            shift.Status,
            shift.Notes);
    }

    /// <summary>Maps an assignment.</summary>
    /// <param name="assignment">The assignment.</param>
    /// <returns>The data transfer object.</returns>
    public static ShiftAssignmentDto ToDto(AssociationShiftAssignment assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        return new ShiftAssignmentDto(assignment.Id, assignment.ShiftId, assignment.VolunteerId, assignment.Status, assignment.ReplacedById);
    }

    /// <summary>Says how many places of a shift are still empty; a volunteer waiting for a substitute covers none.</summary>
    /// <param name="shift">The shift.</param>
    /// <param name="assignments">The assignments of the shift.</param>
    /// <param name="availabilities">The availabilities of the shift.</param>
    /// <returns>The coverage.</returns>
    public static ShiftCoverageDto Coverage(AssociationShift shift, IReadOnlyCollection<AssociationShiftAssignment> assignments, IEnumerable<AssociationShiftAvailability> availabilities)
    {
        ArgumentNullException.ThrowIfNull(shift);
        ArgumentNullException.ThrowIfNull(assignments);
        var covered = assignments.Count(a => string.Equals(a.Status, ShiftRules.Assigned, StringComparison.Ordinal));
        var taken = assignments.Select(a => a.VolunteerId).ToHashSet();
        return new ShiftCoverageDto(
            shift.Id,
            shift.RequiredVolunteers,
            covered,
            Math.Max(0, shift.RequiredVolunteers - covered),
            assignments.Count(a => string.Equals(a.Status, ShiftRules.SubstitutionRequested, StringComparison.Ordinal)),
            [.. availabilities.Where(a => a.IsAvailable && !taken.Contains(a.VolunteerId)).Select(a => a.VolunteerId)]);
    }
}
