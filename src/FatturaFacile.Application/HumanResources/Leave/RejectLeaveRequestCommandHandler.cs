// <copyright file="RejectLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="RejectLeaveRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="book">The leave book.</param>
/// <param name="views">The request views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RejectLeaveRequestCommandHandler(IRepository<LeaveRequest> requests, LeaveBook book, LeaveViews views, IUnitOfWork unitOfWork) : IRequestHandler<RejectLeaveRequestCommand, LeaveRequestDto>
{
    private const string DefaultReason = "Rejected by manager";

    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(RejectLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(RejectLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var leave = await book.RequestAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(leave.Status, LeaveRequestStatuses.Rejected, StringComparison.Ordinal))
        {
            LeaveBook.EnsureDecidable(leave);
            await book.ReleaseAsync(leave, used: false, cancellationToken).ConfigureAwait(false);
            leave.Status = LeaveRequestStatuses.Rejected;
            leave.RejectionReason = request.Reason.Or(fallback: null) is { Length: > 0 } reason ? reason : DefaultReason;
            requests.Update(leave);
            await book.AppendAsync("HR_LEAVE_REJECTED", leave, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }
}
