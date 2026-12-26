// <copyright file="SaveExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Creates or changes a recurring export; a new one first runs tomorrow.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="audit">The audit.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveExportScheduleCommandHandler(
    IRepository<DataExportSchedule> schedules,
    ICurrentUserService currentUser,
    ITenantCalendar calendar,
    DataExportAudit audit,
    IMapper mapper)
    : IRequestHandler<SaveExportScheduleCommand, DataExportScheduleDto>
{
    /// <inheritdoc/>
    public Task<DataExportScheduleDto> Handle(SaveExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataExportScheduleDto> HandleCoreAsync(SaveExportScheduleCommand request, CancellationToken cancellationToken)
    {
        DataExportSchedule schedule;
        if (request.Id is { } id)
        {
            schedule = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.ScheduleNotFound();
            schedules.Update(schedule);
        }
        else
        {
            var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            schedule = new DataExportSchedule
            {
                UserId = currentUser.UserId ?? throw new ForbiddenAccessException("data_export_user_required", "An export needs a user."),
                NextRunOn = today.AddDays(1),
            };
            await schedules.AddAsync(schedule, cancellationToken).ConfigureAwait(false);
        }

        // Whoever changes what is exported also becomes the one whose permissions the exports run with.
        schedule.UserId = currentUser.UserId ?? schedule.UserId;
        schedule.Dataset = request.Dataset!;
        schedule.Frequency = request.Frequency!;
        schedule.Period = request.Period!;
        schedule.IsActive = request.IsActive ?? schedule.IsActive;
        await audit.AppendAsync(
            request.Id is null ? DataExportAudit.ScheduleCreated : DataExportAudit.ScheduleUpdated,
            schedule.Id.ToString("D"),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["dataset"] = schedule.Dataset, ["frequency"] = schedule.Frequency, ["period"] = schedule.Period, ["is_active"] = schedule.IsActive },
            cancellationToken).ConfigureAwait(false);
        return mapper.Map<DataExportScheduleDto>(schedule);
    }
}
