// <copyright file="SubstituteShiftVolunteerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Puts a substitute, active on the day of the shift, in the place of a volunteer.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="volunteers">The volunteers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubstituteShiftVolunteerCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationShiftAssignment> assignments,
    IRepository<AssociationShift> shifts,
    IRepository<AssociationVolunteer> volunteers,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubstituteShiftVolunteerCommand, ShiftAssignmentDto>
{
    /// <inheritdoc/>
    public Task<ShiftAssignmentDto> Handle(SubstituteShiftVolunteerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftAssignmentDto> HandleCoreAsync(SubstituteShiftVolunteerCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var assignment = await assignments.GetByIdAsync(request.AssignmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Assignment not found.");
        if (string.Equals(assignment.Status, ShiftRules.Replaced, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.assignment_not_active", "This assignment no longer covers the shift.");
        }

        var volunteerId = request.VolunteerId!.Value;
        var volunteer = await volunteers.GetByIdAsync(volunteerId, cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("volunteer_id", "The selected volunteer_id does not exist.");
        var shift = await shifts.GetByIdAsync(assignment.ShiftId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Shift not found.");
        var day = DateOnly.FromDateTime(shift.StartsAt);
        if (volunteer.StartedOn > day || volunteer.EndedOn < day)
        {
            throw AssociationErrors.RuleViolation("association_governance.volunteer_not_active", "The volunteer is not active on the day of the shift.");
        }

        if (await assignments.AnyAsync(a => a.ShiftId == shift.Id && a.VolunteerId == volunteerId, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("association_governance.shift_already_assigned", "This volunteer is already on the shift.");
        }

        var replacement = new AssociationShiftAssignment { ShiftId = shift.Id, VolunteerId = volunteerId, Status = ShiftRules.Assigned };
        await assignments.AddAsync(replacement, cancellationToken).ConfigureAwait(false);
        assignment.Status = ShiftRules.Replaced;
        assignment.ReplacedById = replacement.Id;
        assignments.Update(assignment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftMapping.ToDto(replacement);
    }
}
