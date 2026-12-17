// <copyright file="GetCmmsDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Handles <see cref="GetCmmsDashboardQuery"/>.</summary>
/// <param name="reader">The report reader.</param>
/// <param name="orders">The work orders.</param>
/// <param name="qualityDetails">The statuses.</param>
/// <param name="details">The due dates.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCmmsDashboardQueryHandler(
    CmmsReportReader reader,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> qualityDetails,
    IRepository<CmmsWorkOrderDetail> details,
    ITenantCalendar calendar,
    IDateTimeProvider clock) : IRequestHandler<GetCmmsDashboardQuery, CmmsDashboardDto>
{
    /// <inheritdoc/>
    public Task<CmmsDashboardDto> Handle(GetCmmsDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Scope, cancellationToken);
    }

    private static bool IsDone(string status) =>
        string.Equals(status, CmmsWorkOrderVocabulary.Completed, StringComparison.Ordinal) || string.Equals(status, CmmsWorkOrderVocabulary.Closed, StringComparison.Ordinal);

    private async Task<CmmsDashboardDto> HandleCoreAsync(CmmsReportScope parameters, CancellationToken cancellationToken)
    {
        var (from, to) = CmmsReportRules.Period(parameters, clock.UtcNow);
        var all = await reader.AssetsAsync(cancellationToken).ConfigureAwait(false);
        var scope = CmmsReportReader.Scope(all, parameters.AssetId);

        // The scheduled time of a group is the sum of its leaf equipment.
        var equipment = all.Where(x => (scope?.Contains(x.Id) ?? true) && !string.Equals(x.OperationalStatus, "decommissioned", StringComparison.Ordinal)).ToList();
        var parents = equipment.Where(x => x.ParentId is not null).Select(x => x.ParentId!.Value).ToHashSet();
        var hours = equipment.Where(x => !parents.Contains(x.Id)).Sum(x => x.HoursPerDay);
        var failures = await reader.FailuresAsync(from, to, cancellationToken).ConfigureAwait(false);
        var metrics = CmmsReliability.Calculate(failures.Where(x => scope?.Contains(x.AssetId) ?? true).Select(x => x.Times), from, to, hours, clock.UtcNow);

        var open = MaintenanceStatuses.Open;
        var pending = (await orders.ListAsync(x => open.Contains(x.Status), cancellationToken).ConfigureAwait(false))
            .Where(x => scope?.Contains(x.AssetId) ?? true)
            .ToList();
        var pendingIds = pending.ConvertAll(x => x.Id);
        var due = (await details.ListAsync(x => pendingIds.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId, x => x.DueDate);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);

        var period = (await orders.ListAsync(x => x.Status != MaintenanceStatuses.Cancelled && x.CreatedAt >= from && x.CreatedAt <= to, cancellationToken).ConfigureAwait(false))
            .Where(x => scope?.Contains(x.AssetId) ?? true)
            .ToList();
        var periodIds = period.ConvertAll(x => x.Id);
        var extended = (await qualityDetails.ListAsync(x => periodIds.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.WorkOrderId, x => x.ExtendedStatus);
        var statuses = period.ConvertAll(x => CmmsWorkOrderVocabulary.Status(x.Status, extended.GetValueOrDefault(x.Id)));
        var types = period.ConvertAll(x => CmmsWorkOrderVocabulary.Type(x.MaintenanceType));
        var planned = types.Count(x => !string.Equals(x, CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal));

        return new CmmsDashboardDto(metrics)
        {
            OpenWorkOrders = pending.Count,
            OverdueWorkOrders = pending.Count(x => (due.TryGetValue(x.Id, out var date) ? date : x.ScheduledDate) < today),
            PreventiveRatio = period.Count > 0 ? Math.Round(planned * 100m / period.Count, 1, MidpointRounding.AwayFromZero) : 0m,
            MaintenanceCost = new CmmsCostDto(period.Sum(x => x.LaborCost), period.Sum(x => x.PartsCost), period.Sum(x => x.TotalCost)),
            CompletedWorkOrders = statuses.Count(IsDone),
            WorkOrdersByStatus = statuses.GroupBy(x => x, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
            WorkOrdersByType = types.GroupBy(x => x, StringComparer.Ordinal).ToDictionary(x => x.Key, x => x.Count(), StringComparer.Ordinal),
        };
    }
}
