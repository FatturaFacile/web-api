// <copyright file="CancelApprovalRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CancelApprovalRequestCommand"/>.</summary>
/// <param name="requests">The approval requests.</param>
/// <param name="finder">The approval finder.</param>
/// <param name="access">The access rules.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelApprovalRequestCommandHandler(
    IRepository<DmsApprovalRequest> requests,
    DmsApprovalFinder finder,
    DmsAccess access,
    DmsApprovalPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelApprovalRequestCommand, DmsApprovalRequestDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalRequestDto> Handle(CancelApprovalRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalRequestDto> HandleCoreAsync(CancelApprovalRequestCommand command, CancellationToken cancellationToken)
    {
        var viewer = await access.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var approval = await finder.RequireVisibleAsync(command.Id, viewer, cancellationToken).ConfigureAwait(false);

        if (!string.Equals(approval.Status, DmsApprovalStatuses.Pending, StringComparison.Ordinal))
        {
            throw DmsErrors.NotPending();
        }

        if (approval.RequestedBy != viewer.UserId && !viewer.IsManager)
        {
            throw DmsErrors.CannotCancel();
        }

        approval.Status = DmsApprovalStatuses.Cancelled;
        approval.CompletedAt = clock.UtcNow;
        requests.Update(approval);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([approval], withDecisions: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
