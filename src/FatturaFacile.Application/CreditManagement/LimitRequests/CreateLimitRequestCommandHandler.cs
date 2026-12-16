// <copyright file="CreateLimitRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.LimitRequests;

/// <summary>
/// Handles <see cref="CreateLimitRequestCommand"/> (Laravel "LimitRequestService::create"): one request per customer is pending
/// at a time, and it carries the limit in force and the automatic proposal of the latest score.
/// </summary>
/// <param name="requests">The requests.</param>
/// <param name="source">The customer reader.</param>
/// <param name="proposals">The proposal reader.</param>
/// <param name="settings">The settings of the company.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The answer builder.</param>
public sealed class CreateLimitRequestCommandHandler(
    IRepository<CreditLimitRequest> requests,
    CustomerScoringSource source,
    LimitProposalReader proposals,
    ReceivablesSettings settings,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    LimitRequestPresenter presenter) : IRequestHandler<CreateLimitRequestCommand, LimitRequestDto>
{
    /// <inheritdoc/>
    public Task<LimitRequestDto> Handle(CreateLimitRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LimitRequestDto> HandleCoreAsync(CreateLimitRequestCommand command, CancellationToken cancellationToken)
    {
        var customerId = command.CustomerId.Value!.Value;
        await source.EnsureCustomerAsync(customerId, cancellationToken).ConfigureAwait(false);
        if (await requests.AnyAsync(r => r.CustomerId == customerId && r.Status == CreditLimitRequestStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.LimitRequestPending();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (command.ValidUntil.Value is { } until && until < today)
        {
            throw CreditManagementErrors.LimitValidUntilPast();
        }

        var proposal = await proposals.ProposeAsync(customerId, cancellationToken).ConfigureAwait(false);
        var asked = command.RequestedLimit.Value ?? proposal?.ProposedLimit ?? throw CreditManagementErrors.LimitAmountMissing();
        var currency = command.Currency.Value is { Length: > 0 } sent ? sent.ToUpperInvariant() : await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false);
        var created = new CreditLimitRequest
        {
            CustomerId = customerId,
            CurrentLimit = await source.CurrentLimitAsync(customerId, today, cancellationToken).ConfigureAwait(false),
            RequestedLimit = ReceivablesMath.Round(asked),
            ProposedLimit = proposal?.ProposedLimit,
            Currency = currency,
            Status = CreditLimitRequestStatuses.Pending,
            ScoreId = proposal?.ScoreId,
            Reason = command.Reason.Value,
            RequestedBy = currentUser.UserId,
            ValidUntil = command.ValidUntil.Value,
        };
        await requests.AddAsync(created, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(created, cancellationToken).ConfigureAwait(false);
    }
}
