// <copyright file="ProcessMaintenanceSchedulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Instruments;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Schedules;

/// <summary>Handles <see cref="ProcessMaintenanceSchedulesCommand"/>; a plan that already has an open work order is skipped, so runs can repeat.</summary>
/// <param name="finder">The finder of due plans.</param>
/// <param name="raiser">The opener of plan work orders.</param>
/// <param name="orders">The work orders.</param>
/// <param name="instruments">The instruments.</param>
/// <param name="calendar">The tenant calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessMaintenanceSchedulesCommandHandler(
    DueMaintenancePlanFinder finder,
    QmcPlanWorkOrderRaiser raiser,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QualityInstrument> instruments,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<ProcessMaintenanceSchedulesCommand, QmcScheduleSummaryDto>
{
    /// <inheritdoc/>
    public Task<QmcScheduleSummaryDto> Handle(ProcessMaintenanceSchedulesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QmcScheduleSummaryDto> HandleCoreAsync(ProcessMaintenanceSchedulesCommand request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = await finder.FindAsync(today, cancellationToken).ConfigureAwait(false);
        var planIds = due.Select(x => x.Plan.Id).ToList();
        var statuses = MaintenanceStatuses.Open;
        var busy = (await orders.ListAsync(x => x.PlanId != null && planIds.Contains(x.PlanId.Value) && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false))
            .Select(x => x.PlanId!.Value)
            .ToHashSet();
        var created = new List<Guid>();
        var meterTriggered = 0;
        var opened = 0;
        var failed = 0;
        foreach (var item in due.Where(x => !busy.Contains(x.Plan.Id)))
        {
            meterTriggered += item.ByTime ? 0 : 1;
            if (request.DryRun)
            {
                opened++;
                continue;
            }

            try
            {
                var order = await raiser.OpenAsync(item.Plan, scheduledDate: null, cancellationToken).ConfigureAwait(false);
                created.Add(order.Id);
                opened++;
            }
            catch (DomainException)
            {
                // The opener refuses before adding anything (closed or missing asset): the other plans go on.
                failed++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var overdue = (await instruments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
            .Where(x => string.Equals(InstrumentBook.CalibrationStatus(x, today), "overdue", StringComparison.Ordinal))
            .Select(x => x.Code)
            .Order(StringComparer.Ordinal)
            .ToList();
        return new QmcScheduleSummaryDto
        {
            DryRun = request.DryRun,
            PlansDue = due.Count,
            MeterTriggered = meterTriggered,
            WorkOrdersCreated = opened,
            SkippedOpenWorkOrder = due.Count(x => busy.Contains(x.Plan.Id)),
            Failed = failed,
            CalibrationsOverdue = overdue.Count,
            WorkOrderIds = created,
            OverdueInstruments = overdue,
        };
    }
}
