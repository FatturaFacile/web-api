// <copyright file="RunDueExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Queues the export of a due schedule.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="jobs">The exports.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="audit">The audit.</param>
/// <param name="time">The clock.</param>
public sealed class RunDueExportScheduleCommandHandler(
    IRepository<DataExportSchedule> schedules,
    IRepository<DataExportJob> jobs,
    ITenantCalendar calendar,
    DataExportAudit audit,
    TimeProvider time)
    : IRequestHandler<RunDueExportScheduleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RunDueExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var schedule = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (schedule is not { IsActive: true } || schedule.NextRunOn > today)
        {
            return false;
        }

        var (from, to) = DataExportDates.RangeOf(schedule.Period, today);
        var job = new DataExportJob { UserId = schedule.UserId, ScheduleId = schedule.Id, Dataset = schedule.Dataset, PeriodFrom = from, PeriodTo = to };
        job.AssignCompany(schedule.CompanyId);
        await jobs.AddAsync(job, cancellationToken).ConfigureAwait(false);
        schedule.LastRunAt = time.GetUtcNow().UtcDateTime;
        schedule.NextRunOn = DataExportDates.Next(schedule.Frequency, today);
        schedules.Update(schedule);
        await audit.AppendAsync(
            DataExportAudit.Requested,
            job.Id.ToString("D"),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["dataset"] = job.Dataset, ["schedule_id"] = schedule.Id },
            cancellationToken).ConfigureAwait(false);
        return true;
    }
}
