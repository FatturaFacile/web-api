// <copyright file="ReconcileInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="ReconcileInventoryCountCommand"/> (the legacy "InventoryCountService::reconcileSession"). The approval mode of
/// the policy decides: "workflow" compares the net value with the approval threshold of the adjustments (the adjustment is then
/// approved through the adjustment endpoints), "multi_level" asks the levels the variances call for.
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="adjustments">The adjustments.</param>
/// <param name="adjustmentLines">The adjustment lines.</param>
/// <param name="approvals">The approval levels.</param>
/// <param name="poster">The stock poster of the adjustments.</param>
/// <param name="policies">The counting policy.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="access">The current user.</param>
/// <param name="options">The inventory settings.</param>
/// <param name="clock">The clock.</param>
public sealed class ReconcileInventoryCountCommandHandler(
    InventoryCountLoader loader,
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryAdjustmentLine> adjustmentLines,
    IRepository<InventoryCountApproval> approvals,
    InventoryAdjustmentPoster poster,
    CountPolicyReader policies,
    InventoryCountGuard guard,
    InventoryCountAudit audit,
    IDocumentSequence sequence,
    InventoryManagerAccess access,
    IOptions<InventoryOptions> options,
    IDateTimeProvider clock)
    : IRequestHandler<ReconcileInventoryCountCommand, InventoryAdjustmentDto>
{
    /// <summary>
    /// The reason of the adjustment that carries the differences of a count.
    /// </summary>
    public const string AdjustmentReason = "cycle_count_variance";

    /// <inheritdoc/>
    public Task<InventoryAdjustmentDto> Handle(ReconcileInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int LevelsFor(int? level, InventoryCountPolicy policy, int differences) => level switch
    {
        null => 0,
        0 => policy.AutoApproveWithinTolerance || differences == 0 ? 0 : 1,
        _ => level.Value,
    };

    private async Task<InventoryAdjustmentDto> HandleCoreAsync(ReconcileInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureReconcileAsync(session, cancellationToken).ConfigureAwait(false);
        var all = await loader.LinesAsync(session.Id, cancellationToken).ConfigureAwait(false);
        if (all.Any(l => l.RecountRequired))
        {
            throw InventoryCountErrors.PendingRecount();
        }

        var counted = all.Where(l => l.CountedQuantity is not null).ToList();
        if (counted.Count == 0)
        {
            throw InventoryCountErrors.NoCounts();
        }

        var differing = counted.Where(l => l.DiscrepancyQuantity != 0m).ToList();
        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var userId = access.UserId;
        var now = clock.UtcNow;
        var number = (await sequence.NextAsync(DocumentTypes.InventoryAdjustment, now.Year, cancellationToken).ConfigureAwait(false)).Number;
        var adjustment = new InventoryAdjustment(session.WarehouseId, number, AdjustmentReason, userId);
        adjustment.AssignCompany(session.CompanyId);
        var rows = differing.ConvertAll(l => new InventoryAdjustmentLine(adjustment.Id, l.StockItemId, l.WarehouseBinId, InventoryMath.Quantity(l.DiscrepancyQuantity), InventoryMath.Quantity(l.UnitCost), l.LotId));
        var net = InventoryAdjustmentPoster.NetValue(rows);
        adjustment.SetValue(net, notes: null);

        int? level = policy.IsMultiLevel
            ? CountVarianceMath.ApprovalLevel(policy, [.. differing.Select(l => (l.DiscrepancyValuation, l.VariancePercentage))])
            : null;
        var approvalLevels = LevelsFor(level, policy, rows.Count);
        var requiresApproval = level is null ? Math.Abs(net) > options.Value.AdjustmentApprovalThreshold : approvalLevels > 0;
        if (requiresApproval)
        {
            adjustment.SubmitForApproval();
        }
        else
        {
            adjustment.Approve(userId, now);
        }

        await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await adjustmentLines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        if (requiresApproval && level is not null)
        {
            for (var step = 1; step <= approvalLevels; step++)
            {
                var role = step == 1 ? InventoryCountApproval.WarehouseManagerRole : InventoryCountApproval.FinanceRole;
                await approvals.AddAsync(new InventoryCountApproval(session.Id, adjustment.Id, step, role), cancellationToken).ConfigureAwait(false);
            }
        }

        if (!requiresApproval)
        {
            await poster.PostAsync(adjustment, rows, userId, cancellationToken).ConfigureAwait(false);
        }

        session.SubmitDifferences(adjustment.Id, policy.ApprovalMode, approvalLevels, requiresApproval, requiresApproval ? null : userId, now);
        sessions.Update(session);
        await audit.RecordAsync(
            session.Id,
            InventoryCountEvent.DifferencesSubmitted,
            userId,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["net_value"] = net, ["approval_levels"] = approvalLevels, ["adjustment_id"] = adjustment.Id },
            lineId: null,
            cancellationToken).ConfigureAwait(false);
        return InventoryAdjustmentDto.From(adjustment, warehouse: null);
    }
}
