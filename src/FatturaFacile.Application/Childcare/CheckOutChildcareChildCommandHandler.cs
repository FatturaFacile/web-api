// <copyright file="CheckOutChildcareChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Checks a child out.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="days">The day reader.</param>
/// <param name="attendances">The attendances.</param>
/// <param name="persons">The reference persons.</param>
/// <param name="presenter">The attendance presenter.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class CheckOutChildcareChildCommandHandler(
    ChildcareAccessGate gate,
    ChildcareDayReader days,
    IRepository<ChildcareAttendance> attendances,
    IRepository<ChildcareReferencePerson> persons,
    ChildcareAttendancePresenter presenter,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<CheckOutChildcareChildCommand, ChildcareAttendanceDto>
{
    /// <inheritdoc/>
    public Task<ChildcareAttendanceDto> Handle(CheckOutChildcareChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareAttendanceDto> HandleCoreAsync(CheckOutChildcareChildCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        var child = await days.RequireReferencedChildAsync(request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var person = await persons.GetByIdAsync(request.PickedUpBy!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.UnknownReference("picked_up_by");
        var moment = ChildcareClock.TryParseMoment(request.At, out var given) ? given : timeProvider.GetUtcNow();
        var day = DateOnly.FromDateTime(moment.Date);
        var found = await attendances.ListAsync(a => a.ChildId == child.Id && a.Date == day, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || found[0].CheckInAt is not { } arrival)
        {
            throw ChildcareErrors.RuleViolation("childcare.not_checked_in", "The child is not checked in today.");
        }

        var attendance = found[0];
        if (attendance.CheckOutAt is not null)
        {
            throw ChildcareErrors.RuleViolation("childcare.already_checked_out", "The child is already checked out.");
        }

        if (person.ChildId != child.Id || !person.CanPickUp)
        {
            throw ChildcareErrors.RuleViolation("childcare.pickup_not_authorised", "This person is not authorised to pick the child up.");
        }

        if (moment.UtcDateTime < arrival)
        {
            throw ChildcareErrors.RuleViolation("childcare.check_out_before_check_in", "The check-out precedes the check-in.");
        }

        attendance.CheckOutAt = moment.UtcDateTime;
        attendance.CheckedOutBy = currentUser.UserId;
        attendance.PickedUpBy = person.Id;
        attendances.Update(attendance);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(attendance);
    }
}
