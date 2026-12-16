// <copyright file="CollectionCaseEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Collection;

/// <summary>
/// What keeps a collection case consistent (Laravel "CollectionCaseService"): the status follows what is going on (an open
/// dispute makes the case disputed, a pending promise to pay makes it promised, an escalating step makes it escalated), the
/// amounts are re-read from the receivables, and a case with nothing outstanding is resolved. The methods save their changes.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="caseInvoices">The invoices of the cases.</param>
/// <param name="promises">The promises to pay.</param>
/// <param name="disputes">The disputes.</param>
/// <param name="steps">The steps of the dunning strategies.</param>
/// <param name="receivables">The open invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one engine, injected.")]
public sealed class CollectionCaseEngine(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditCaseInvoice> caseInvoices,
    IRepository<CreditPromiseToPay> promises,
    IRepository<CreditDispute> disputes,
    IRepository<CreditDunningStep> steps,
    CollectionReceivables receivables,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    /// <summary>Fails when the case is closed.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="field">The field the error is reported on.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The case is resolved or written off.</exception>
    public static void EnsureOpen(CreditCollectionCase collectionCase, string field = "status")
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        if (collectionCase.IsClosed)
        {
            throw CreditManagementErrors.CaseClosed(field);
        }
    }

    /// <summary>Sets the status and the next action day of an open case from what is going on in it.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The same case, up to date.</returns>
    public Task<CreditCollectionCase> SettleAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return SettleCoreAsync(collectionCase, cancellationToken);
    }

    /// <summary>Re-reads what is still owed on the invoices of the case; a case with nothing outstanding is resolved.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The same case, up to date.</returns>
    public Task<CreditCollectionCase> RefreshAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return RefreshCoreAsync(collectionCase, cancellationToken);
    }

    /// <summary>Closes the case as resolved or written off; its pending promises are cancelled.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="status">The closing status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the case is closed.</returns>
    public Task CloseAsync(CreditCollectionCase collectionCase, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return CloseCoreAsync(collectionCase, status, cancellationToken);
    }

    /// <summary>Gets the earliest due date of the invoices of the case that still have something outstanding.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The due date, or <see langword="null"/> when no such invoice has one.</returns>
    public Task<DateOnly?> OldestDueAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return OldestDueCoreAsync(collectionCase, cancellationToken);
    }

    /// <summary>Gets the step of the strategy that follows the last one the case ran.</summary>
    /// <param name="collectionCase">The case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The next step, or <see langword="null"/> when the case has no strategy or the strategy has no further step.</returns>
    public Task<CreditDunningStep?> NextStepAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(collectionCase);
        return NextStepCoreAsync(collectionCase, cancellationToken);
    }

    private async Task<CreditCollectionCase> SettleCoreAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (collectionCase.IsClosed)
        {
            return collectionCase;
        }

        var caseId = collectionCase.Id;
        var order = collectionCase.CurrentStepOrder;
        var step = collectionCase.StrategyId is { } strategyId && order > 0
            ? (await steps.ListAsync(s => s.StrategyId == strategyId && s.StepOrder == order, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            : null;
        var pending = (await promises.ListAsync(p => p.CaseId == caseId && p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.PromisedOn)
            .FirstOrDefault();
        var disputed = await disputes.AnyAsync(d => d.CaseId == caseId && (d.Status == CreditDisputeStatuses.Open || d.Status == CreditDisputeStatuses.UnderReview), cancellationToken).ConfigureAwait(false);
        collectionCase.Status = (disputed, pending, step?.Escalates == true, order > 0) switch
        {
            (true, _, _, _) => CreditCaseStatuses.Disputed,
            (_, not null, _, _) => CreditCaseStatuses.Promised,
            (_, _, true, _) => CreditCaseStatuses.Escalated,
            (_, _, _, true) => CreditCaseStatuses.InDunning,
            _ => CreditCaseStatuses.Open,
        };
        collectionCase.NextActionOn = pending is not null ? pending.PromisedOn.AddDays(1) : await NextActionOnAsync(collectionCase, cancellationToken).ConfigureAwait(false);
        cases.Update(collectionCase);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return collectionCase;
    }

    private async Task<CreditCollectionCase> RefreshCoreAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        var open = (await receivables.OpenInvoicesAsync(collectionCase.CustomerId, cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.InvoiceId);
        var caseId = collectionCase.Id;
        var outstanding = 0m;
        foreach (var row in await caseInvoices.ListAsync(i => i.CaseId == caseId, cancellationToken).ConfigureAwait(false))
        {
            row.OutstandingAmount = open.TryGetValue(row.InvoiceId, out var invoice) ? invoice.Outstanding : 0m;
            caseInvoices.Update(row);
            outstanding += row.OutstandingAmount;
        }

        collectionCase.OutstandingAmount = ReceivablesMath.Round(outstanding);
        cases.Update(collectionCase);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!collectionCase.IsClosed && outstanding <= 0m)
        {
            await CloseCoreAsync(collectionCase, CreditCaseStatuses.Resolved, cancellationToken).ConfigureAwait(false);
            return collectionCase;
        }

        return await SettleCoreAsync(collectionCase, cancellationToken).ConfigureAwait(false);
    }

    private async Task CloseCoreAsync(CreditCollectionCase collectionCase, string status, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var caseId = collectionCase.Id;
        foreach (var promise in await promises.ListAsync(p => p.CaseId == caseId && p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            promise.Status = CreditPromiseStatuses.Cancelled;
            promise.ResolvedOn = today;
            promises.Update(promise);
        }

        collectionCase.Status = status;
        collectionCase.ClosedOn = today;
        collectionCase.NextActionOn = null;
        cases.Update(collectionCase);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<DateOnly?> OldestDueCoreAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        var caseId = collectionCase.Id;
        var rows = await caseInvoices.ListAsync(i => i.CaseId == caseId && i.OutstandingAmount > 0m && i.DueOn != null, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : rows.Min(i => i.DueOn);
    }

    private async Task<CreditDunningStep?> NextStepCoreAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        if (collectionCase.StrategyId is not { } strategyId)
        {
            return null;
        }

        var order = collectionCase.CurrentStepOrder;
        return (await steps.ListAsync(s => s.StrategyId == strategyId && s.StepOrder > order, cancellationToken).ConfigureAwait(false))
            .OrderBy(s => s.StepOrder)
            .FirstOrDefault();
    }

    private async Task<DateOnly?> NextActionOnAsync(CreditCollectionCase collectionCase, CancellationToken cancellationToken)
    {
        var oldest = await OldestDueCoreAsync(collectionCase, cancellationToken).ConfigureAwait(false);
        if (collectionCase.StrategyId is null || oldest is not { } due)
        {
            return null;
        }

        var next = await NextStepCoreAsync(collectionCase, cancellationToken).ConfigureAwait(false);
        return next is null ? null : due.AddDays(next.DaysAfterDue);
    }
}
