// <copyright file="CancelLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="CancelLeaveRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="book">The leave book.</param>
/// <param name="views">The request views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelLeaveRequestCommandHandler(
    IRepository<LeaveRequest> requests,
    LeaveBook book,
    LeaveViews views,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelLeaveRequestCommand, LeaveRequestDto>
{
    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(CancelLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(CancelLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        var pending = string.Equals(leave.Status, LeaveRequestStatuses.Pending, StringComparison.Ordinal);
        if (!pending && !(string.Equals(leave.Status, LeaveRequestStatuses.Approved, StringComparison.Ordinal) && leave.StartDate > DateOnly.FromDateTime(now)))
        {
            throw HrErrors.LeaveNotCancellable();
        }

        await book.ReleaseAsync(leave, used: !pending, cancellationToken).ConfigureAwait(false);
        leave.Status = LeaveRequestStatuses.Cancelled;
        leave.IsLocked = false;
        leave.CancelledAt = now;
        leave.CancelledByUserId = currentUser.UserId;
        leave.CancellationReason = request.Reason.Value;
        requests.Update(leave);
        await book.AppendAsync("HR_LEAVE_CANCELLED", leave, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
