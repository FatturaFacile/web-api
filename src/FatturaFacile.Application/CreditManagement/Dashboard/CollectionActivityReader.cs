// <copyright file="CollectionActivityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Exposure;
using FatturaFacile.Application.CreditManagement.Scoring;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CreditManagement.Dashboard;

/// <summary>
/// Reads the collection side for the credit dashboard and the worklist (Laravel "CreditDashboardService"): the cases still being
/// worked, the pending promises to pay and the open disputes.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="caseInvoices">The invoices of the cases.</param>
/// <param name="promises">The promises to pay.</param>
/// <param name="disputes">The disputes.</param>
/// <param name="source">The customer reader.</param>
public sealed class CollectionActivityReader(
    IRepository<CreditCollectionCase> cases,
    IRepository<CreditCaseInvoice> caseInvoices,
    IRepository<CreditPromiseToPay> promises,
    IRepository<CreditDispute> disputes,
    CustomerScoringSource source) : ICreditCollectionActivity
{
    /// <inheritdoc/>
    public async Task<CollectionActivitySnapshot> SnapshotAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var open = await OpenCasesAsync(collectorId: null, cancellationToken).ConfigureAwait(false);
        var pending = await promises.ListAsync(p => p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var undecided = await disputes.ListAsync(d => d.Status == CreditDisputeStatuses.Open || d.Status == CreditDisputeStatuses.UnderReview, cancellationToken).ConfigureAwait(false);
        return new CollectionActivitySnapshot(
            new CreditDashboardCasesDto
            {
                OpenCount = open.Count,
                OutstandingAmount = ReceivablesMath.Round(open.Sum(c => c.OutstandingAmount)),
                ByStatus = CreditCaseStatuses.All.ToDictionary(status => status, status => open.Count(c => string.Equals(c.Status, status, StringComparison.Ordinal)), StringComparer.Ordinal),
            },
            new CreditDashboardPromisesDto
            {
                PendingCount = pending.Count,
                PendingAmount = ReceivablesMath.Round(pending.Sum(p => p.PromisedAmount)),
                PastDueCount = pending.Count(p => p.PromisedOn < today),
            },
            new CreditDashboardDisputesDto
            {
                OpenCount = undecided.Count,
                OpenAmount = ReceivablesMath.Round(undecided.Sum(d => d.DisputedAmount)),
            });
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<WorklistItemDto>> WorklistAsync(DateOnly today, Guid? collectorId, bool dueOnly, CancellationToken cancellationToken)
    {
        var open = await OpenCasesAsync(collectorId, cancellationToken).ConfigureAwait(false);
        if (open.Count == 0)
        {
            return [];
        }

        var caseIds = open.Select(c => c.Id).ToList();
        var oldest = (await caseInvoices.ListAsync(i => caseIds.Contains(i.CaseId) && i.OutstandingAmount > 0m && i.DueOn != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.CaseId)
            .ToDictionary(g => g.Key, g => g.Min(i => i.DueOn!.Value));
        var pending = (await promises.ListAsync(p => caseIds.Contains(p.CaseId) && p.Status == CreditPromiseStatuses.Pending, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.PromisedOn)
            .GroupBy(p => p.CaseId)
            .ToDictionary(g => g.Key, g => g.First());
        var names = await source.NamesAsync([.. open.Select(c => c.CustomerId).Distinct()], cancellationToken).ConfigureAwait(false);
        var rows = open
            .Select(c => (Case: c, IsDue: c.NextActionOn is { } next && next <= today))
            .Where(row => !dueOnly || row.IsDue)
            .Select(row => new WorklistItemDto
            {
                Id = row.Case.Id,
                CaseNumber = row.Case.CaseNumber,
                CustomerId = row.Case.CustomerId,
                CustomerName = names.GetValueOrDefault(row.Case.CustomerId) ?? "-",
                Status = row.Case.Status,
                Priority = row.Case.Priority,
                CollectorId = row.Case.CollectorId,
                OutstandingAmount = row.Case.OutstandingAmount,
                Currency = row.Case.Currency,
                CurrentStepOrder = row.Case.CurrentStepOrder,
                NextActionOn = row.Case.NextActionOn,
                IsActionDue = row.IsDue,
                DaysOverdue = oldest.TryGetValue(row.Case.Id, out var due) ? CreditAgingBuckets.DaysOverdue(due, today) : 0,
                PendingPromise = pending.TryGetValue(row.Case.Id, out var promise)
                    ? new WorklistPromiseDto { Id = promise.Id, PromisedAmount = promise.PromisedAmount, PromisedOn = promise.PromisedOn }
                    : null,
            });
        return
        [
            .. rows
                .OrderBy(r => r.IsActionDue ? 0 : 1)
                .ThenBy(r => r.NextActionOn ?? DateOnly.MaxValue)
                .ThenBy(r => CreditCasePriorities.Rank(r.Priority))
                .ThenByDescending(r => r.OutstandingAmount),
        ];
    }

    private Task<IReadOnlyList<CreditCollectionCase>> OpenCasesAsync(Guid? collectorId, CancellationToken cancellationToken) =>
        cases.ListAsync(
            c => c.Status != CreditCaseStatuses.Resolved && c.Status != CreditCaseStatuses.WrittenOff && (collectorId == null || c.CollectorId == collectorId),
            cancellationToken);
}
