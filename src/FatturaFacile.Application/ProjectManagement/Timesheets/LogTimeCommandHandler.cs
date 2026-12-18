// <copyright file="LogTimeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="LogTimeCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="pricing">The pricing of hours.</param>
/// <param name="people">The person rules.</param>
/// <param name="access">The project rights.</param>
/// <param name="entries">The time entries.</param>
/// <param name="memberships">The company memberships.</param>
/// <param name="tenants">The current company.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class LogTimeCommandHandler(
    TimeEntryBook book,
    TimeEntryPricing pricing,
    TimesheetAccess people,
    PrjAccess access,
    IRepository<PrjTimeEntry> entries,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<LogTimeCommand, TimeEntryDto>
{
    /// <inheritdoc/>
    public Task<TimeEntryDto> Handle(LogTimeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TimeEntryDto> HandleCoreAsync(LogTimeCommand request, CancellationToken cancellationToken)
    {
        var fields = request.Fields;
        var project = await book.ProjectAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var me = people.Me();
        var person = request.UserId.Value ?? me;
        if (person != me || fields.CustomCostRate.Value is not null || fields.CustomChargeRate.Value is not null)
        {
            await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        }

        if (person != me
            && (tenants.TenantId is not { } tenantId
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == person, cancellationToken).ConfigureAwait(false)))
        {
            throw PrjErrors.AssigneeNotMember();
        }

        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw TimesheetErrors.ProjectClosedForTime(project.Status);
        }

        var date = fields.WorkDate.Value!.Value;
        var period = await book.OpenWeekAsync(person, date, cancellationToken).ConfigureAwait(false);
        await book.CheckTaskAsync(project.Id, fields.TaskId.Value, cancellationToken).ConfigureAwait(false);

        var entry = new PrjTimeEntry
        {
            ProjectId = project.Id,
            TaskId = fields.TaskId.Value,
            UserId = person,
            WorkDate = date,
            HoursWorked = CostFigures.Amount(fields.HoursWorked.Value!.Value),
            OvertimeHours = CostFigures.Amount(fields.OvertimeHours.Value ?? 0m),
            IsBillable = fields.IsBillable.Value ?? true,
            WorkSummary = fields.WorkSummary.Value,
            TimesheetPeriodId = period?.Id,
        };
        if (entry.OvertimeHours > entry.HoursWorked)
        {
            throw TimesheetErrors.OvertimeRange();
        }

        await pricing.ApplyAsync(project, entry, fields.Role.Value, fields.CustomCostRate.Value, fields.CustomChargeRate.Value, cancellationToken).ConfigureAwait(false);
        if (request.Submit.Value == true)
        {
            // Submitted on its own: the entry follows the single-entry approval, not the weekly one.
            entry.Status = PrjTimesheetVocabulary.EntrySubmitted;
            entry.SubmittedAt = clock.GetUtcNow().UtcDateTime;
            entry.TimesheetPeriodId = null;
        }

        entry.AssignCompany(project.CompanyId);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        await book.SettleAsync(person, date, [entry.TimesheetPeriodId], cancellationToken).ConfigureAwait(false);
        return mapper.Map<TimeEntryDto>(entry);
    }
}
