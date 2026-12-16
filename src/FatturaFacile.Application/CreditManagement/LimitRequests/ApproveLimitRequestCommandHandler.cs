// <copyright file="ApproveLimitRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>
/// Handles <see cref="ApproveLimitRequestCommand"/> (Laravel "LimitRequestService::approve"): an approver other than the
/// requester decides, a limit above the proposal needs a note, and the limit is stored where the sales credit check reads it.
/// </summary>
/// <param name="requests">The requests.</param>
/// <param name="access">The approval permission.</param>
/// <param name="writer">Puts the limit in force.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class ApproveLimitRequestCommandHandler(
    IRepository<CreditLimitRequest> requests,
    CreditApprovalAccess access,
    ApprovedLimitWriter writer,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    LimitRequestPresenter presenter) : IRequestHandler<ApproveLimitRequestCommand, LimitRequestDto>
{
    /// <inheritdoc/>
    public Task<LimitRequestDto> Handle(ApproveLimitRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> HandleCoreAsync(ApproveLimitRequestCommand command, CancellationToken cancellationToken)
    {
        var limitRequest = await requests.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.LimitRequestNotFound();
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        LimitRequestRules.EnsureDecidable(limitRequest, currentUser.UserId);
        var approved = ReceivablesMath.Round(command.ApprovedLimit.Value ?? limitRequest.RequestedLimit);
        var note = command.DecisionNote.Value;
        if (limitRequest.ProposedLimit is { } proposed && approved > proposed && string.IsNullOrWhiteSpace(note))
        {
            throw CreditManagementErrors.LimitNoteRequired(proposed.ToString("0.00", CultureInfo.InvariantCulture));
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var validUntil = command.ValidUntil.Value ?? limitRequest.ValidUntil;
        if (validUntil is { } until && until < today)
        {
            throw CreditManagementErrors.LimitValidUntilPast();
        }

        await writer.ApplyAsync(limitRequest, approved, today, validUntil, note, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        limitRequest.Status = CreditLimitRequestStatuses.Approved;
        limitRequest.ApprovedLimit = approved;
        limitRequest.DecidedBy = currentUser.UserId;
        limitRequest.DecidedAt = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        limitRequest.DecisionNote = note;
        limitRequest.ValidUntil = validUntil;
        requests.Update(limitRequest);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(limitRequest, cancellationToken).ConfigureAwait(false);
    }
}
