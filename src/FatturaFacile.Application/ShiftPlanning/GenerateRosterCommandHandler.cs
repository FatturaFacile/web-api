// <copyright file="GenerateRosterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Handles <see cref="GenerateRosterCommand"/>. Every shift is saved before the next one is checked, so the rules see the plan built
/// so far (overlaps, rest, consecutive days, weekly hours).
/// </summary>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="writer">The assignment writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateRosterCommandHandler(
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    IRepository<RosterShiftAssignment> assignments,
    IRepository<HrEmployeeRecord> employees,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    RosterAssignmentWriter writer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateRosterCommand, RosterGenerationResultDto>
{
    /// <inheritdoc/>
    public Task<RosterGenerationResultDto> Handle(GenerateRosterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<Slot> OpenSlots(GenerateRosterCommand request, RosterSchedulePeriod period, IReadOnlyDictionary<Guid, RosterShiftTemplate> active)
    {
        var slots = new List<Slot>();
        foreach (var (key, count) in request.OpenSlots ?? new Dictionary<string, decimal>(StringComparer.Ordinal))
        {
            if (!active.TryGetValue(Guid.Parse(key), out var template))
            {
                continue;
            }

            for (var day = period.StartDate; day <= period.EndDate; day = day.AddDays(1))
            {
                for (var i = 0; i < (int)count; i++)
                {
                    slots.Add(new Slot(day, template, EmployeeId: null, SkillId: null));
                }
            }
        }

        return slots;
    }

    private async Task<RosterGenerationResultDto> HandleCoreAsync(GenerateRosterCommand request, CancellationToken cancellationToken)
    {
        var employeeIds = request.EmployeeIds?.Select(x => x!.Value).ToList() ?? [];
        var templateIds = request.ShiftTemplateIds?.Select(x => x!.Value).ToList() ?? [];
        var source = request.SourcePeriodId is { } sourceId
            ? await periods.GetByIdAsync(sourceId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.UnknownReference("source_period_id")
            : null;
        await EnsureReferencesAsync(employeeIds, templateIds, cancellationToken).ConfigureAwait(false);
        var period = await CreatePeriodAsync(request, source, cancellationToken).ConfigureAwait(false);
        var slots = source is null
            ? await PatternSlotsAsync(request, period, employeeIds, templateIds, cancellationToken).ConfigureAwait(false)
            : await CloneSlotsAsync(source, period, cancellationToken).ConfigureAwait(false);
        var open = 0;
        var blocking = 0;
        var warnings = 0;
        foreach (var slot in slots.OrderBy(s => s.Date))
        {
            var written = await writer.WriteAsync(new RosterAssignmentWrite(period, slot.Template, slot.Date, slot.EmployeeId, slot.SkillId, Existing: null, RejectBlocking: false), cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            open += slot.EmployeeId is null ? 1 : 0;
            blocking += written.Report is { HasBlocking: true } ? 1 : 0;
            warnings += written.Report?.WarningIssues().Count ?? 0;
        }

        return new RosterGenerationResultDto { Period = RosterViews.PeriodOf(period), Created = slots.Count, Open = open, Blocking = blocking, Warnings = warnings };
    }

    private async Task EnsureReferencesAsync(List<Guid> employeeIds, List<Guid> templateIds, CancellationToken cancellationToken)
    {
        var distinctEmployees = employeeIds.Distinct().ToList();
        if (distinctEmployees.Count > 0 && await employees.CountAsync(x => distinctEmployees.Contains(x.Id), cancellationToken).ConfigureAwait(false) != distinctEmployees.Count)
        {
            throw RosterErrors.UnknownReference("employee_ids");
        }

        var distinctTemplates = templateIds.Distinct().ToList();
        if (distinctTemplates.Count > 0 && await templates.CountAsync(x => distinctTemplates.Contains(x.Id), cancellationToken).ConfigureAwait(false) != distinctTemplates.Count)
        {
            throw RosterErrors.UnknownReference("shift_template_ids");
        }
    }

    private async Task<string> DefaultJurisdictionAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var country = tenant?.Country;
        return country is not null && RosterJurisdictions.All.Contains(country, StringComparer.Ordinal) ? country : RosterJurisdictions.Switzerland;
    }

    private async Task<RosterSchedulePeriod> CreatePeriodAsync(GenerateRosterCommand request, RosterSchedulePeriod? source, CancellationToken cancellationToken)
    {
        var start = request.StartDate!.Value;
        var type = request.PeriodType!;
        var end = RosterPeriodRules.EndOf(type, start);
        var location = request.LocationOrDepartmentId;
        var line = request.ProductionLineId;
        if (await periods.AnyAsync(p => p.LocationOrDepartmentId == location && p.ProductionLineId == line && p.StartDate <= end && p.EndDate >= start, cancellationToken).ConfigureAwait(false))
        {
            throw RosterErrors.PeriodOverlap();
        }

        var period = new RosterSchedulePeriod
        {
            LocationOrDepartmentId = location ?? source?.LocationOrDepartmentId,
            ProductionLineId = line ?? source?.ProductionLineId,
            PeriodType = type,
            Jurisdiction = request.Jurisdiction ?? await DefaultJurisdictionAsync(cancellationToken).ConfigureAwait(false),
            StartDate = start,
            EndDate = end,
            Status = RosterStatuses.Draft,
        };
        RosterPeriodRules.AssertWellFormed(period);
        await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    private async Task<List<Slot>> PatternSlotsAsync(GenerateRosterCommand request, RosterSchedulePeriod period, List<Guid> employeeIds, List<Guid> templateIds, CancellationToken cancellationToken)
    {
        var active = (await templates.ListAsync(x => x.IsActive && templateIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var ordered = templateIds.Select(id => active.GetValueOrDefault(id)).OfType<RosterShiftTemplate>().ToList();
        if (ordered.Count == 0 || employeeIds.Count == 0 || request.Pattern is null)
        {
            throw RosterErrors.PatternIncomplete();
        }

        var slots = RosterRotationPlanner.Plan(request.Pattern, period.StartDate, period.EndDate, employeeIds.Count, ordered.Count)
            .Select(s => new Slot(s.Date, ordered[s.TemplateIndex], employeeIds[s.EmployeeIndex], SkillId: null))
            .ToList();
        slots.AddRange(OpenSlots(request, period, active));
        return slots;
    }

    private async Task<List<Slot>> CloneSlotsAsync(RosterSchedulePeriod source, RosterSchedulePeriod period, CancellationToken cancellationToken)
    {
        var offset = period.StartDate.DayNumber - source.StartDate.DayNumber;
        var stored = (await assignments.ListAsync(x => x.RosterSchedulePeriodId == source.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.ShiftDate)
            .ThenBy(x => x.StartAt)
            .ThenBy(x => x.Id)
            .ToList();
        var templateIds = stored.Select(x => x.ShiftTemplateId).Distinct().ToList();
        var kinds = (await templates.ListAsync(x => templateIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var slots = new List<Slot>();
        foreach (var shift in stored)
        {
            var date = shift.ShiftDate.AddDays(offset);
            if (kinds.TryGetValue(shift.ShiftTemplateId, out var template) && date >= period.StartDate && date <= period.EndDate)
            {
                slots.Add(new Slot(date, template, shift.EmployeeId, shift.RequiredRoleOrSkillId));
            }
        }

        return slots;
    }

    private sealed record Slot(DateOnly Date, RosterShiftTemplate Template, Guid? EmployeeId, Guid? SkillId);
}
