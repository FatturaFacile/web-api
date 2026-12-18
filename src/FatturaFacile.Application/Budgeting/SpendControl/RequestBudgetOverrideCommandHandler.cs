// <copyright file="RequestBudgetOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Handles <see cref="RequestBudgetOverrideCommand"/>.</summary>
/// <param name="overrides">The overrides.</param>
/// <param name="dimensions">The dimensions.</param>
/// <param name="availability">The availability.</param>
/// <param name="audit">The audit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestBudgetOverrideCommandHandler(
    IRepository<BudgetOverride> overrides,
    BudgetSpendDimensions dimensions,
    BudgetAvailabilityCalculator availability,
    BudgetAuditTrail audit,
    BudgetOverridePresenter presenter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RequestBudgetOverrideCommand, BudgetOverrideDto>
{
    /// <inheritdoc/>
    public Task<BudgetOverrideDto> Handle(RequestBudgetOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetOverrideDto> HandleCoreAsync(RequestBudgetOverrideCommand request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        if (request.ValidUntil.Value < today)
        {
            throw BudgetErrors.OverrideExpiryPast();
        }

        var scope = request.Scope.Value ?? BudgetOverrideScopes.Document;
        var document = string.Equals(scope, BudgetOverrideScopes.Document, StringComparison.Ordinal);
        await dimensions.EnsureAsync(request.AccountId.Value, request.CostCenterId.Value, request.ProjectId.Value, cancellationToken).ConfigureAwait(false);
        var sourceType = request.SourceType.Value;
        var sourceId = request.SourceId.Value;
        if (document && await overrides.AnyAsync(
            o => o.SourceType == sourceType && o.SourceId == sourceId && (o.Status == BudgetOverrideStatuses.Pending || o.Status == BudgetOverrideStatuses.Approved),
            cancellationToken).ConfigureAwait(false))
        {
            throw BudgetErrors.OverrideAlreadyOpen();
        }

        var requested = BudgetNumbers.Round(request.RequestedAmount.Value!.Value, 2);
        var figures = await availability.ForAsync(
            new SpendRequest
            {
                SourceType = sourceType ?? BudgetSourceTypes.Requisition,
                SourceId = sourceId,
                Stage = BudgetSpendStages.Submit,
                Amount = requested,
                AccountId = request.AccountId.Value,
                CostCenterId = request.CostCenterId.Value,
                ProjectId = request.ProjectId.Value,
                Date = request.Date.Value ?? today,
            },
            cancellationToken).ConfigureAwait(false);
        var value = new BudgetOverride
        {
            Scope = scope,
            SourceType = document ? sourceType : null,
            SourceId = document ? sourceId : null,
            SourceNumber = request.SourceNumber.Value,
            AccountId = request.AccountId.Value,
            CostCenterId = request.CostCenterId.Value,
            ProjectId = request.ProjectId.Value,
            FiscalYear = figures.FiscalYear,
            RequestedAmount = requested,
            ShortfallAmount = Math.Max(0m, figures.Actual + figures.Committed + requested - figures.Budget),
            Reason = request.Reason.Value!,
            RequestedBy = currentUser.UserId,
            ValidUntil = request.ValidUntil.Value,
        };
        await overrides.AddAsync(value, cancellationToken).ConfigureAwait(false);
        await audit.RecordSubjectAsync(
            BudgetAuditSubjects.Override,
            value.Id,
            "request",
            new BudgetAuditDetails
            {
                ToStatus = value.Status,
                Comment = value.Reason.Length > 1000 ? value.Reason[..1000] : value.Reason,
                Payload = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["requested"] = BudgetNumbers.Amount(requested),
                    ["shortfall"] = BudgetNumbers.Amount(value.ShortfallAmount),
                    ["scope"] = scope,
                },
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(value);
    }
}
