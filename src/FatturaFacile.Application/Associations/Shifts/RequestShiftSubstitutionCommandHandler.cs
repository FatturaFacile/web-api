// <copyright file="RequestShiftSubstitutionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>Marks an assignment as waiting for a substitute.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestShiftSubstitutionCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationShiftAssignment> assignments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestShiftSubstitutionCommand, ShiftAssignmentDto>
{
    /// <inheritdoc/>
    public Task<ShiftAssignmentDto> Handle(RequestShiftSubstitutionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftAssignmentDto> HandleCoreAsync(RequestShiftSubstitutionCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var assignment = await assignments.GetByIdAsync(request.AssignmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Assignment not found.");
        if (!string.Equals(assignment.Status, ShiftRules.Assigned, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.assignment_not_active", "This assignment no longer covers the shift.");
        }

        assignment.Status = ShiftRules.SubstitutionRequested;
        assignments.Update(assignment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftMapping.ToDto(assignment);
    }
}
