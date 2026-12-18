// <copyright file="UpdateTimeEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="UpdateTimeEntryCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="pricing">The pricing of hours.</param>
/// <param name="access">The project rights.</param>
/// <param name="entries">The time entries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateTimeEntryCommandHandler(TimeEntryBook book, TimeEntryPricing pricing, PrjAccess access, IRepository<PrjTimeEntry> entries, IMapper mapper)
    : IRequestHandler<UpdateTimeEntryCommand, TimeEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeEntryDto> Handle(UpdateTimeEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeEntryDto> HandleCoreAsync(UpdateTimeEntryCommand request, CancellationToken cancellationToken)
    {
        var fields = request.Fields;
        var entry = await book.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var project = await book.ProjectAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false);
        if (fields.CustomCostRate.Value is not null || fields.CustomChargeRate.Value is not null)
        {
            await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        }

        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw TimesheetErrors.ProjectClosedForTime(project.Status);
        }

        var previous = entry.TimesheetPeriodId;
        if (fields.WorkDate.Value is { } date && date != entry.WorkDate)
        {
            var target = await book.OpenWeekAsync(entry.UserId, date, cancellationToken).ConfigureAwait(false);
            entry.WorkDate = date;
            entry.TimesheetPeriodId = target?.Id;
        }

        var taskId = fields.TaskId.Or(entry.TaskId);
        await book.CheckTaskAsync(project.Id, taskId, cancellationToken).ConfigureAwait(false);
        entry.TaskId = taskId;
        entry.HoursWorked = CostFigures.Amount(fields.HoursWorked.Value ?? entry.HoursWorked);
        entry.OvertimeHours = CostFigures.Amount(fields.OvertimeHours.HasValue ? fields.OvertimeHours.Value ?? 0m : entry.OvertimeHours);
        entry.IsBillable = fields.IsBillable.Value ?? entry.IsBillable;
        entry.WorkSummary = fields.WorkSummary.Or(entry.WorkSummary);
        if (entry.OvertimeHours > entry.HoursWorked)
        {
            throw TimesheetErrors.OvertimeRange();
        }

        await pricing.ApplyAsync(project, entry, fields.Role.Or(entry.Role), fields.CustomCostRate.Value, fields.CustomChargeRate.Value, cancellationToken).ConfigureAwait(false);
        entries.Update(entry);
        await book.SettleAsync(entry.UserId, entry.WorkDate, [previous, entry.TimesheetPeriodId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeEntryDto>(entry);
    }
}
