// <copyright file="DecideBudgetOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="DecideBudgetOverrideCommand"/>; the requester never approves or rejects their own request.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="settings">The settings.</param>
/// <param name="access">The access.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideBudgetOverrideCommandHandler(
    IRepository<BudgetOverride> overrides,
    IRepository<BudgetSetting> settings,
    BudgetOverrideAccess access,
    BudgetAuditTrail audit,
    BudgetOverridePresenter presenter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<DecideBudgetOverrideCommand, BudgetOverrideDto>
{
    /// <summary>The approval action.</summary>
    public const string Approve = "approve";

    /// <summary>The rejection action.</summary>
    public const string Reject = "reject";

    /// <summary>The withdrawal action.</summary>
    public const string Cancel = "cancel";

    /// <inheritdoc/>
    public Task<BudgetOverrideDto> Handle(DecideBudgetOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetOverrideDto> HandleCoreAsync(DecideBudgetOverrideCommand request, CancellationToken cancellationToken)
    {
        var value = await overrides.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BudgetErrors.OverrideNotFound();
        var from = value.Status;
        if (string.Equals(request.Action, Cancel, StringComparison.Ordinal))
        {
            var own = value.RequestedBy == currentUser.UserId;
            if (!own && !await access.CanDecideAsync(cancellationToken).ConfigureAwait(false))
            {
                throw new ForbiddenAccessException();
            }

            if (!string.Equals(from, BudgetOverrideStatuses.Pending, StringComparison.Ordinal) && !string.Equals(from, BudgetOverrideStatuses.Approved, StringComparison.Ordinal))
            {
                throw BudgetErrors.OverrideNotOpen();
            }

            value.Status = BudgetOverrideStatuses.Cancelled;
        }
        else
        {
            await DecideAsync(value, request, cancellationToken).ConfigureAwait(false);
        }

        overrides.Update(value);
        await audit.RecordSubjectAsync(
            BudgetAuditSubjects.Override,
            value.Id,
            request.Action,
            new BudgetAuditDetails
            {
                FromStatus = from,
                ToStatus = value.Status,
                Comment = request.Comment.Value,
                Payload = string.Equals(request.Action, Approve, StringComparison.Ordinal)
                    ? new Dictionary<string, object?>(StringComparer.Ordinal) { ["approved_amount"] = BudgetNumbers.Amount(value.ApprovedAmount ?? 0m), ["valid_until"] = value.ValidUntil }
                    : null,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(value);
    }

    private async Task DecideAsync(BudgetOverride value, DecideBudgetOverrideCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureCanDecideAsync(cancellationToken).ConfigureAwait(false);
        var approve = string.Equals(request.Action, Approve, StringComparison.Ordinal);
        if (!approve && string.IsNullOrWhiteSpace(request.Comment.Value))
        {
            throw BudgetErrors.ReasonRequired();
        }

        if (!string.Equals(value.Status, BudgetOverrideStatuses.Pending, StringComparison.Ordinal))
        {
            throw BudgetErrors.OverrideNotPending();
        }

        if (value.RequestedBy == currentUser.UserId)
        {
            throw BudgetErrors.OverrideFourEyes();
        }

        if (approve)
        {
            var today = DateOnly.FromDateTime(clock.UtcNow);
            var until = request.ValidUntil.Value ?? value.ValidUntil;
            if (until is null)
            {
                var company = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
                until = today.AddDays((company.Count > 0 ? company[0] : new BudgetSetting()).OverrideValidityDays);
            }

            if (until < today)
            {
                throw BudgetErrors.OverrideExpiryPast();
            }

            var fallback = value.ShortfallAmount > 0m ? value.ShortfallAmount : value.RequestedAmount;
            value.ApprovedAmount = BudgetNumbers.Round(request.ApprovedAmount.Value ?? fallback, 2);
            value.ValidUntil = until;
        }

        value.Status = approve ? BudgetOverrideStatuses.Approved : BudgetOverrideStatuses.Rejected;
        value.DecidedBy = currentUser.UserId;
        value.DecidedAt = clock.UtcNow;
        value.DecisionComment = request.Comment.Value;
    }
}
