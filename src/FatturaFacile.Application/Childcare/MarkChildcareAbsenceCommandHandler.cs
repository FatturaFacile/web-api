// <copyright file="MarkChildcareAbsenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records an absence.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="days">The day reader.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="presenter">The attendance presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MarkChildcareAbsenceCommandHandler(
    ChildcareAccessGate gate,
    ChildcareDayReader days,
    IRepository<ChildcareAttendance> attendances,
    ChildcareAttendancePresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MarkChildcareAbsenceCommand, ChildcareAttendanceDto>
{
    /// <inheritdoc/>
    public Task<ChildcareAttendanceDto> Handle(MarkChildcareAbsenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareAttendanceDto> HandleCoreAsync(MarkChildcareAbsenceCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var child = await days.RequireReferencedChildAsync(request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var day = request.Date!.Value;
        if (!ChildcareDayReader.IsEnrolledOn(child, day))
        {
            throw ChildcareErrors.RuleViolation("childcare.not_enrolled", "The child is not enrolled on that day.");
        }

        var found = await attendances.ListAsync(a => a.ChildId == child.Id && a.Date == day, cancellationToken).ConfigureAwait(false);
        var attendance = found.Count > 0 ? found[0] : new ChildcareAttendance { ChildId = child.Id, Date = day };
        if (attendance.CheckInAt is not null)
        {
            throw ChildcareErrors.RuleViolation("childcare.absence_after_check_in", "A checked-in child is corrected, not marked absent.");
        }

        attendance.Status = ChildcareAttendanceStatuses.Absent;
        attendance.AbsenceReason = request.Reason;
        if (found.Count > 0)
        {
            attendances.Update(attendance);
        }
        else
        {
            await attendances.AddAsync(attendance, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(attendance);
    }
}
