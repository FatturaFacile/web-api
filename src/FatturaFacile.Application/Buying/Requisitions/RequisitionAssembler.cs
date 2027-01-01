// <copyright file="RequisitionAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Builds the <see cref="RequisitionDto"/> of a requisition with its lines, approval history, document links and approval
/// steps.
/// </summary>
/// <param name="lines">The line writer (reads the lines).</param>
/// <param name="logs">The approval log repository.</param>
/// <param name="links">The document link repository.</param>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="projects">The project lookup.</param>
/// <param name="users">The user directory.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RequisitionAssembler(
    RequisitionLineWriter lines,
    IRepository<RequisitionApprovalLog> logs,
    IRepository<RequisitionDocumentLink> links,
    IRepository<CostCenter> costCenters,
    IProjectLookup projects,
    IUserDirectory users,
    IMapper mapper)
{
    /// <summary>
    /// Maps the header of a requisition (no relations).
    /// </summary>
    /// <param name="r">The requisition.</param>
    /// <returns>The DTO.</returns>
    public static RequisitionDto Header(PurchaseRequisition r)
    {
        ArgumentNullException.ThrowIfNull(r);
        return new RequisitionDto(
            r.Id,
            r.TenantId,
            r.RequisitionNumber,
            r.Title,
            r.RequesterUserId,
            r.DepartmentId,
            r.CostCenterId,
            r.ProjectId,
            r.Urgency,
            r.RequestedDeliveryDate,
            r.EconomicJustification,
            r.Currency,
            r.TotalEstimatedAmount,
            r.Status,
            r.BudgetCheckSnapshot,
            r.BudgetWarningAcknowledged,
            r.CurrentApprovalLevel,
            r.IsLocked,
            r.Notes,
            r.SubmittedAt,
            r.ApprovedAt,
            r.RejectedAt,
            r.RejectionReason,
            r.CancelledAt,
            r.ConvertedAt,
            r.CreatedAt,
            r.UpdatedAt);
    }

    /// <summary>
    /// Builds the full DTO.
    /// </summary>
    /// <param name="requisition">The requisition.</param>
    /// <param name="withSteps">Whether the approval steps are computed (detail view).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<RequisitionDto> AssembleAsync(PurchaseRequisition requisition, bool withSteps, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(requisition);
        return AssembleCoreAsync(requisition, withSteps, cancellationToken);
    }

    /// <summary>
    /// Adds the names of the requesters, cost centers and projects, of the headers and of their lines.
    /// </summary>
    /// <param name="items">The requisitions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisitions with the names.</returns>
    public Task<IReadOnlyList<RequisitionDto>> WithNamesAsync(IReadOnlyList<RequisitionDto> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return WithNamesCoreAsync(items, cancellationToken);
    }

    private static List<RequisitionApprovalStepDto> Steps(PurchaseRequisition requisition, IReadOnlyList<RequisitionApprovalLog> history)
    {
        var steps = new List<RequisitionApprovalStepDto>();
        foreach (var tier in RequisitionApprovalChain.Read(requisition.ApprovalChain))
        {
            var decision = history.LastOrDefault(l => l.ApprovalStepLevel == tier.Level && StatusMatch.In(l.Action, RequisitionApprovalLog.Approved, RequisitionApprovalLog.Rejected));
            var waiting = StatusMatch.Is(requisition.Status, RequisitionStatuses.PendingApproval) && requisition.CurrentApprovalLevel == tier.Level;
            var status = decision?.Action ?? (waiting ? "pending" : "upcoming");
            steps.Add(new RequisitionApprovalStepDto(tier.Level, tier.Label, tier.ApproverType, tier.ApproverValue, status, decision?.ApproverUserId, decision?.ActedAt, decision?.Comment));
        }

        return steps;
    }

    private async Task<RequisitionDto> AssembleCoreAsync(PurchaseRequisition requisition, bool withSteps, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(requisition.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<RequisitionApprovalLog> history = [.. (await logs.ListAsync(l => l.PurchaseRequisitionId == requisition.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.ActedAt).ThenBy(l => l.Id)];
        IReadOnlyList<RequisitionDocumentLink> documents = [.. (await links.ListAsync(l => l.PurchaseRequisitionId == requisition.Id, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.CreatedAt)];
        var dto = Header(requisition) with
        {
            Lines = mapper.Map<IReadOnlyList<RequisitionLineDto>>(rows),
            ApprovalLogs = mapper.Map<IReadOnlyList<RequisitionApprovalLogDto>>(history),
            DocumentLinks = mapper.Map<IReadOnlyList<RequisitionDocumentLinkDto>>(documents),
            ApprovalSteps = withSteps ? Steps(requisition, history) : null,
        };
        return (await WithNamesCoreAsync([dto], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<IReadOnlyList<RequisitionDto>> WithNamesCoreAsync(IReadOnlyList<RequisitionDto> items, CancellationToken cancellationToken)
    {
        var allLines = items.SelectMany(i => i.Lines ?? []).ToList();
        var centerIds = items.Select(i => i.CostCenterId).Concat(allLines.Select(l => l.CostCenterId)).OfType<Guid>().Distinct().ToList();
        var projectIds = items.Select(i => i.ProjectId).Concat(allLines.Select(l => l.ProjectId)).OfType<Guid>().Distinct().ToList();
        var centers = (await costCenters.ListAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var named = await projects.LabelsAsync(projectIds, cancellationToken).ConfigureAwait(false);
        var requesters = new Dictionary<Guid, string?>();
        foreach (var userId in items.Select(i => i.RequesterUserId).Distinct())
        {
            requesters[userId] = (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false))?.Name;
        }

        CostCenter? Center(Guid? id) => id is { } key ? centers.GetValueOrDefault(key) : null;
        ProjectLabel? ProjectOf(Guid? id) => id is { } key ? named.GetValueOrDefault(key) : null;

        return
        [
            .. items.Select(i => i with
            {
                RequesterName = requesters.GetValueOrDefault(i.RequesterUserId),
                CostCenterCode = Center(i.CostCenterId)?.Code,
                CostCenterName = Center(i.CostCenterId)?.Name,
                ProjectCode = ProjectOf(i.ProjectId)?.Number,
                ProjectName = ProjectOf(i.ProjectId)?.Name,
                Lines = i.Lines is null
                    ? null
                    : [.. i.Lines.Select(l => l with { CostCenterCode = Center(l.CostCenterId)?.Code, CostCenterName = Center(l.CostCenterId)?.Name, ProjectName = ProjectOf(l.ProjectId)?.Name })],
            }),
        ];
    }
}
