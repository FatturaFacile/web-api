// <copyright file="GetInventoryCountVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="GetInventoryCountVarianceQuery"/> (the legacy "CountWorkflowController::variance" and "CountVarianceReportService").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="adjustments">The adjustments.</param>
/// <param name="approvals">The approval levels.</param>
/// <param name="policies">The counting policy.</param>
/// <param name="guard">The authorization of the count workflow.</param>
public sealed class GetInventoryCountVarianceQueryHandler(
    InventoryCountLoader loader,
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryCountApproval> approvals,
    CountPolicyReader policies,
    InventoryCountGuard guard)
    : IRequestHandler<GetInventoryCountVarianceQuery, InventoryCountVarianceDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountVarianceDto> Handle(GetInventoryCountVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);

    private async Task<InventoryCountVarianceDto> HandleCoreAsync(GetInventoryCountVarianceQuery request, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureVarianceViewerAsync(cancellationToken).ConfigureAwait(false);
        var warehouse = await loader.WarehouseAsync(session, cancellationToken).ConfigureAwait(false);
        var lines = await loader.LinesAsync(session.Id, cancellationToken).ConfigureAwait(false);
        var policy = await policies.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var counted = lines.Where(l => l.CountedQuantity is not null).ToList();
        var differing = counted.Where(l => l.DiscrepancyQuantity != 0m).ToList();
        var level = CountVarianceMath.ApprovalLevel(policy, [.. differing.Select(l => (l.DiscrepancyValuation, l.VariancePercentage))]);
        var adjustment = session.InventoryAdjustmentId is { } adjustmentId
            ? await adjustments.GetByIdAsync(adjustmentId, cancellationToken).ConfigureAwait(false)
            : null;
        var levels = adjustment is null
            ? []
            : (await approvals.ListAsync(a => a.InventoryAdjustmentId == adjustment.Id, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.Level).ToList();
        var summary = new InventoryCountVarianceSummaryDto(
            lines.Count,
            counted.Count,
            lines.Count - counted.Count,
            differing.Count,
            lines.Count(l => l.RecountRequired),
            Money(lines.Sum(l => l.SystemValue)),
            Money(differing.Sum(l => Math.Abs(l.DiscrepancyValuation))),
            Money(differing.Sum(l => l.DiscrepancyValuation)),
            policy.ApprovalMode,
            policy.IsMultiLevel ? level : null,
            level == 0);
        return new InventoryCountVarianceDto(
            InventoryCountSessionDto.From(session, warehouse, lines: null, revealFirstCount: false),
            summary,
            [.. lines.Select(l => InventoryCountLineMap.From(l, reveal: true, revealFirstCount: true))],
            [.. levels.Select(InventoryCountApprovalDto.From)],
            adjustment is null ? null : InventoryCountAdjustmentRefDto.From(adjustment));
    }
}
