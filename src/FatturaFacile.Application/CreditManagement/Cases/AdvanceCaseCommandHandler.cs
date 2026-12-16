// <copyright file="AdvanceCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CreditManagement.Collection;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>
/// Handles <see cref="AdvanceCaseCommand"/> (Laravel "CollectionCaseService::advance"): a step can only run once the oldest
/// invoice of the case is as many days overdue as the step asks for.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="promises">The promises to pay.</param>
/// <param name="actions">The actions done on the cases.</param>
/// <param name="engine">The case engine.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currentUser">The authenticated user.</param>
/// <param name="presenter">The answer builder.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one handler, injected.")]
public sealed class AdvanceCaseCommandHandler(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditPromiseToPay> promises,
    IRepository<CreditCollectionAction> actions,
    CollectionCaseEngine engine,
    ITenantCalendar calendar,
    ICurrentUserService currentUser,
    CollectionCasePresenter presenter) : IRequestHandler<AdvanceCaseCommand, CollectionCaseDto>
{
    /// <inheritdoc/>
    public Task<CollectionCaseDto> Handle(AdvanceCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CollectionCaseDto> HandleCoreAsync(AdvanceCaseCommand command, CancellationToken cancellationToken)
    {
        var found = await cases.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNotFound();
        CollectionCaseEngine.EnsureOpen(found);
        var caseId = found.Id;
        if (string.Equals(found.Status, CreditCaseStatuses.Disputed, StringComparison.Ordinal))
        {
            throw CreditManagementErrors.CaseDisputed();
        }

        if (await promises.AnyAsync(p => p.CaseId == caseId && p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.CasePromisePending();
        }

        if (found.StrategyId is null)
        {
            throw CreditManagementErrors.CaseNoStrategy();
        }

        var step = await engine.NextStepAsync(found, cancellationToken).ConfigureAwait(false) ?? throw CreditManagementErrors.CaseNoMoreSteps();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var oldest = await engine.OldestDueAsync(found, cancellationToken).ConfigureAwait(false);
        var days = oldest is { } due ? CreditAgingBuckets.DaysOverdue(due, today) : 0;
        if (days < step.DaysAfterDue)
        {
            throw CreditManagementErrors.CaseStepNotDue(step.DaysAfterDue, days);
        }

        await actions.AddAsync(
            new CreditCollectionAction
            {
                CaseId = found.Id,
                StepId = step.Id,
                ActionType = CreditActionTypes.DunningStep,
                Channel = step.Channel,
                PerformedOn = today,
                PerformedBy = currentUser.UserId,
                FeeAmount = step.FeeAmount,
                Outcome = command.Outcome.Value,
            },
            cancellationToken).ConfigureAwait(false);
        found.CurrentStepOrder = step.StepOrder;
        cases.Update(found);
        _ = await engine.SettleAsync(found, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(found, cancellationToken).ConfigureAwait(false);
    }
}
