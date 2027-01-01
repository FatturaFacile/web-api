// <copyright file="ListRequisitionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="ListRequisitionsQuery"/> (Laravel "GetPurchaseRequisitionsHandler" and "GetPendingApprovalsHandler").
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="logs">The history repository.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="assembler">Adds the names of requesters, cost centers and projects.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRequisitionsQueryHandler(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseRequisitionLine> lines,
    IRepository<RequisitionApprovalLog> logs,
    RequisitionAccess access,
    IGridQuery gridQuery,
    RequisitionAssembler assembler,
    IMapper mapper)
    : IRequestHandler<ListRequisitionsQuery, GridResult<RequisitionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RequisitionDto>> Handle(ListRequisitionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IOrderedQueryable<PurchaseRequisition> Order(IQueryable<PurchaseRequisition> query, string? sort)
    {
        var requested = string.IsNullOrWhiteSpace(sort) ? "-created_at" : sort.Trim();
        var descending = requested.StartsWith('-', StringComparison.Ordinal);
        return requested.TrimStart('-') switch
        {
            "requisition_number" => descending ? query.OrderByDescending(r => r.RequisitionNumber) : query.OrderBy(r => r.RequisitionNumber),
            "total_estimated_amount" => descending ? query.OrderByDescending(r => (double)r.TotalEstimatedAmount) : query.OrderBy(r => (double)r.TotalEstimatedAmount),
            "required_by_date" => descending ? query.OrderByDescending(r => r.RequestedDeliveryDate) : query.OrderBy(r => r.RequestedDeliveryDate),
            "created_at" => descending ? query.OrderByDescending(r => r.CreatedAt) : query.OrderBy(r => r.CreatedAt),
            _ => query.OrderByDescending(r => r.CreatedAt),
        };
    }

    private async Task<GridResult<RequisitionDto>> HandleCoreAsync(ListRequisitionsQuery request, CancellationToken cancellationToken)
    {
        var query = requisitions.Query();
        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(r => r.Status == status);
        }

        if (request.Urgency is { Length: > 0 } urgency)
        {
            query = query.Where(r => r.Urgency == urgency);
        }

        if (request.RequesterId is { } requester)
        {
            query = query.Where(r => r.RequesterUserId == requester);
        }

        if (request.CostCenterId is { } costCenter)
        {
            var viaLines = lines.Query().Where(l => l.CostCenterId == costCenter).Select(l => l.PurchaseRequisitionId);
            query = query.Where(r => r.CostCenterId == costCenter || viaLines.Contains(r.Id));
        }

        if (request.ProjectId is { } project)
        {
            var viaLines = lines.Query().Where(l => l.ProjectId == project).Select(l => l.PurchaseRequisitionId);
            query = query.Where(r => r.ProjectId == project || viaLines.Contains(r.Id));
        }

        if (request.DateFrom is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.CreatedAt >= start);
        }

        if (request.DateTo is { } to)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(r => r.CreatedAt < end);
        }

        if (request.Search is { Length: > 0 } search)
        {
            var term = search.Trim().ToLowerInvariant();
            var viaLines = lines.Query().Where(l => l.Description.ToLowerInvariant().Contains(term, StringComparison.Ordinal)).Select(l => l.PurchaseRequisitionId);
            var viaHeader = query.Where(r => r.RequisitionNumber.ToLowerInvariant().Contains(term, StringComparison.Ordinal) || r.Title.ToLowerInvariant().Contains(term, StringComparison.Ordinal));
            var viaJustification = query.Where(r => r.EconomicJustification != null && r.EconomicJustification.ToLowerInvariant().Contains(term, StringComparison.Ordinal));
            var matching = viaHeader.Select(r => r.Id).Union(viaJustification.Select(r => r.Id)).Union(viaLines);
            query = query.Where(r => matching.Contains(r.Id));
        }

        if (request.PendingForCaller)
        {
            var ids = await PendingIdsAsync(cancellationToken).ConfigureAwait(false);
            query = query.Where(r => ids.Contains(r.Id));
        }

        var result = await gridQuery.ExecuteAsync(
            Order(query, request.Sort).ThenBy(r => r.Id),
            RequisitionListing.Columns,
            request.Grid,
            rows => rows.Select(r => RequisitionAssembler.Header(r)),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var pageIds = page.Items.Select(r => r.Id).ToList();
        var grouped = (await lines.ListAsync(l => pageIds.Contains(l.PurchaseRequisitionId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.LineNumber)
            .GroupBy(l => l.PurchaseRequisitionId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<RequisitionLineDto>)[.. g.Select(mapper.Map<RequisitionLineDto>)]);
        var named = (await assembler.WithNamesAsync([.. page.Items.Select(r => r with { Lines = grouped.GetValueOrDefault(r.Id, []) })], cancellationToken).ConfigureAwait(false))
            .ToDictionary(r => r.Id);
        return result.Map(r => named[r.Id]);
    }

    private async Task<List<Guid>> PendingIdsAsync(CancellationToken cancellationToken)
    {
        var actor = access.RequireUserId();
        var role = await access.RoleAsync(cancellationToken).ConfigureAwait(false);
        var pending = await requisitions.ListAsync(r => r.Status == RequisitionStatuses.PendingApproval, cancellationToken).ConfigureAwait(false);
        var approvals = await logs.ListAsync(l => l.Action == RequisitionApprovalLog.Approved && l.ApproverUserId == actor, cancellationToken).ConfigureAwait(false);
        var approved = approvals.Select(l => l.PurchaseRequisitionId).ToHashSet();
        return
        [
            .. pending
                .Where(r => !access.IsOwnerOf(r) && !approved.Contains(r.Id) && RequisitionApprovalChain.Read(r.ApprovalChain).FirstOrDefault(t => t.Level == r.CurrentApprovalLevel) is { } tier && RequisitionApprovalChain.AllowsActor(actor, role, tier))
                .Select(r => r.Id),
        ];
    }
}
