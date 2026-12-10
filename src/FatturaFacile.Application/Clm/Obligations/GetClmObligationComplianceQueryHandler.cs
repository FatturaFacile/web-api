// <copyright file="GetClmObligationComplianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Clm.Obligations;

/// <summary>
/// Handles <see cref="GetClmObligationComplianceQuery"/>: the counters follow the contract and owner filters, the list follows
/// every filter and is ordered by due day. Compliance is the share of completed obligations among the ones not waived.
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="contracts">The contracts.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class GetClmObligationComplianceQueryHandler(
    IRepository<ClmContractObligation> obligations,
    IRepository<ClmContractAgreement> contracts,
    IGridQuery gridQuery,
    ClmPresenter presenter,
    ITenantCalendar calendar) : IRequestHandler<GetClmObligationComplianceQuery, ClmObligationComplianceResult>
{
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<ClmObligationComplianceResult> Handle(GetClmObligationComplianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<ClmContractObligation> Narrow(IQueryable<ClmContractObligation> query, ClmObligationFilter filter, DateOnly today)
    {
        if (filter.ContractId is { } contractId)
        {
            query = query.Where(o => o.ContractId == contractId);
        }

        if (filter.OwnerUserId is { } owner)
        {
            query = query.Where(o => o.OwnerUserId == owner);
        }

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            var status = filter.Status;
            query = query.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(filter.ObligationType))
        {
            var type = filter.ObligationType;
            query = query.Where(o => o.ObligationType == type);
        }

        if (filter.DueWithinDays is { } days)
        {
            var last = today.AddDays(days);
            var open = new[] { ClmObligationStatuses.Pending, ClmObligationStatuses.InProgress };
            query = query.Where(o => open.Contains(o.Status) && o.DueDate >= today && o.DueDate <= last);
        }

        return query;
    }

    private static decimal ComplianceRate(int total, int completed, int waived) =>
        total == 0 ? Hundred : Math.Round(completed / (decimal)Math.Max(1, total - waived) * Hundred, 2, MidpointRounding.AwayFromZero);

    private Task<int> CountAsync(ClmObligationFilter filter, string? status, CancellationToken cancellationToken)
    {
        return (filter.ContractId, filter.OwnerUserId) switch
        {
            (null, null) => obligations.CountAsync(o => status == null || o.Status == status, cancellationToken),
            ({ } contractId, null) => obligations.CountAsync(o => o.ContractId == contractId && (status == null || o.Status == status), cancellationToken),
            (null, { } owner) => obligations.CountAsync(o => o.OwnerUserId == owner && (status == null || o.Status == status), cancellationToken),
            ({ } contractId, { } owner) => obligations.CountAsync(o => o.ContractId == contractId && o.OwnerUserId == owner && (status == null || o.Status == status), cancellationToken),
        };
    }

    private async Task<ClmObligationSummaryDto> SummariseAsync(ClmObligationFilter filter, CancellationToken cancellationToken)
    {
        var total = await CountAsync(filter, status: null, cancellationToken).ConfigureAwait(false);
        var pending = await CountAsync(filter, ClmObligationStatuses.Pending, cancellationToken).ConfigureAwait(false);
        var inProgress = await CountAsync(filter, ClmObligationStatuses.InProgress, cancellationToken).ConfigureAwait(false);
        var completed = await CountAsync(filter, ClmObligationStatuses.Completed, cancellationToken).ConfigureAwait(false);
        var overdue = await CountAsync(filter, ClmObligationStatuses.Overdue, cancellationToken).ConfigureAwait(false);
        var waived = await CountAsync(filter, ClmObligationStatuses.Waived, cancellationToken).ConfigureAwait(false);
        return new ClmObligationSummaryDto(total, pending, inProgress, completed, overdue, waived, ComplianceRate(total, completed, waived));
    }

    private async Task<ClmObligationComplianceResult> HandleCoreAsync(GetClmObligationComplianceQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var summary = await SummariseAsync(request.Filter, cancellationToken).ConfigureAwait(false);
        var source = Narrow(obligations.Query(), request.Filter, today).OrderBy(o => o.DueDate);
        var result = await gridQuery.ExecuteAsync(source, ClmObligationGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return new ClmObligationComplianceResult(summary, GridResult.FromValues<ClmObligationRowDto>(values));
        }

        var page = result.Page!;
        var contractIds = page.Items.Select(o => o.ContractId).Distinct().ToList();
        var parents = (await contracts.ListAsync(c => contractIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var names = new Dictionary<Guid, string?>();
        var rows = new List<ClmObligationRowDto>(page.Items.Count);
        foreach (var obligation in page.Items)
        {
            string? ownerName = null;
            if (obligation.OwnerUserId is { } ownerId && !names.TryGetValue(ownerId, out ownerName))
            {
                ownerName = await presenter.OwnerNameAsync(ownerId, cancellationToken).ConfigureAwait(false);
                names[ownerId] = ownerName;
            }

            _ = parents.TryGetValue(obligation.ContractId, out var parent);
            rows.Add(new ClmObligationRowDto(
                obligation.Id,
                obligation.ContractId,
                parent?.ContractNumber,
                parent?.Title,
                obligation.Title,
                obligation.Description,
                obligation.ObligationType,
                obligation.OwnerUserId,
                ownerName,
                obligation.DueDate,
                obligation.RecurrenceRule,
                obligation.Status,
                obligation.CompletedAt,
                obligation.CompletedByUserId,
                obligation.EvidenceDocumentId,
                obligation.CompletionNotes,
                obligation.ParentObligationId));
        }

        return new ClmObligationComplianceResult(summary, GridResult.FromPage(new GridPagedResult<ClmObligationRowDto>(rows, page.Total, page.CurrentPage, page.PerPage)));
    }
}
