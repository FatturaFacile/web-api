// <copyright file="CheckInChildcareChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Checks a child in.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="days">The day reader.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="presenter">The attendance presenter.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CheckInChildcareChildCommandHandler(
    ChildcareAccessGate gate,
    ChildcareDayReader days,
    IRepository<ChildcareAttendance> attendances,
    ChildcareAttendancePresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CheckInChildcareChildCommand, ChildcareAttendanceDto>
{
    /// <inheritdoc/>
    public Task<ChildcareAttendanceDto> Handle(CheckInChildcareChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareAttendanceDto> HandleCoreAsync(CheckInChildcareChildCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var child = await days.RequireReferencedChildAsync(request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var moment = ChildcareClock.TryParseMoment(request.At, out var given) ? given : timeProvider.GetUtcNow();
        var day = DateOnly.FromDateTime(moment.Date);
        if (!ChildcareDayReader.IsEnrolledOn(child, day))
        {
            throw ChildcareErrors.RuleViolation("childcare.not_enrolled", "The child is not enrolled on that day.");
        }

        var found = await attendances.ListAsync(a => a.ChildId == child.Id && a.Date == day, cancellationToken).ConfigureAwait(false);
        var attendance = found.Count > 0 ? found[0] : new ChildcareAttendance { ChildId = child.Id, Date = day };
        if (attendance.CheckInAt is not null)
        {
            throw ChildcareErrors.RuleViolation("childcare.already_checked_in", "The child is already checked in today.");
        }

        attendance.Status = ChildcareAttendanceStatuses.Present;
        attendance.AbsenceReason = null;
        attendance.CheckInAt = moment.UtcDateTime;
        attendance.CheckedInBy = currentUser.UserId;
        attendance.TemperatureProtected = presenter.Seal(request.Temperature);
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
