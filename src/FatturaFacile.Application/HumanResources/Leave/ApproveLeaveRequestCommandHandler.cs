// <copyright file="ApproveLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="ApproveLeaveRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="book">The leave book.</param>
/// <param name="views">The request views.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveLeaveRequestCommandHandler(
    IRepository<LeaveRequest> requests,
    LeaveBook book,
    LeaveViews views,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveLeaveRequestCommand, LeaveRequestDto>
{
    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(ApproveLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(leave.Status, LeaveRequestStatuses.Approved, StringComparison.Ordinal))
        {
            LeaveBook.EnsureDecidable(leave);
            var balance = await book.BalanceAsync(leave, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeaveBalanceMissing();
            book.Approve(leave, balance, currentUser.UserId);
            book.Touch(balance);
            requests.Update(leave);
            await book.AppendAsync("HR_LEAVE_APPROVED", leave, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
