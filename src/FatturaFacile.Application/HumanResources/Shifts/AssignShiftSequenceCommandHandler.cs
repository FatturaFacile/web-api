// <copyright file="AssignShiftSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="AssignShiftSequenceCommand"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignShiftSequenceCommandHandler(IRepository<ShiftSequenceAssignment> assignments, IUnitOfWork unitOfWork)
    : IRequestHandler<AssignShiftSequenceCommand, ShiftSequenceAssignmentDto>
{
    /// <inheritdoc/>
    public Task<ShiftSequenceAssignmentDto> Handle(AssignShiftSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ShiftSequenceAssignmentDto> HandleCoreAsync(AssignShiftSequenceCommand request, CancellationToken cancellationToken)
    {
        var assignment = new ShiftSequenceAssignment
        {
            EmployeeId = request.EmployeeId.Value!.Value,
            ShiftSequenceId = request.ShiftSequenceId.Value!.Value,
            StartDate = request.StartDate.Value!.Value,
            EndDate = request.EndDate.Or(fallback: null),
            OffsetDays = request.OffsetDays.Or(fallback: null) ?? 0,
        };
        await assignments.AddAsync(assignment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ShiftViews.AssignmentOf(assignment);
    }
}
