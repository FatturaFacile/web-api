// <copyright file="RejectLimitRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>Handles <see cref="RejectLimitRequestCommand"/> (Laravel "LimitRequestService::reject").</summary>
/// <param name="requests">The requests.</param>
/// <param name="access">The approval permission.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class RejectLimitRequestCommandHandler(
    IRepository<CreditLimitRequest> requests,
    CreditApprovalAccess access,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    LimitRequestPresenter presenter) : IRequestHandler<RejectLimitRequestCommand, LimitRequestDto>
{
    /// <inheritdoc/>
    public Task<LimitRequestDto> Handle(RejectLimitRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> HandleCoreAsync(RejectLimitRequestCommand command, CancellationToken cancellationToken)
    {
        var limitRequest = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.LimitRequestNotFound();
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        LimitRequestRules.EnsureDecidable(limitRequest, currentUser.UserId);
        limitRequest.Status = CreditLimitRequestStatuses.Rejected;
        limitRequest.DecidedBy = currentUser.UserId;
        limitRequest.DecidedAt = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        limitRequest.DecisionNote = command.DecisionNote.Value;
        requests.Update(limitRequest);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(limitRequest, cancellationToken).ConfigureAwait(false);
    }
}
