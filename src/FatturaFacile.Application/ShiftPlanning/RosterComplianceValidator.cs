// <copyright file="RosterComplianceValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Checks a shift of an employee against the rules: overlaps, leave, the contract, the skill, the mandatory certificates and the
/// labour rules of the jurisdiction, and prices it with its supplements.
/// </summary>
/// <param name="assignments">The assignments.</param>
/// <param name="templates">The templates.</param>
/// <param name="directory">The employee directory.</param>
/// <param name="absences">The leave and certificates.</param>
public sealed class RosterComplianceValidator(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterShiftTemplate> templates,
    RosterEmployeeDirectory directory,
    RosterAbsenceSource absences)
{
    private const int NeighbourDays = 15;

    /// <summary>Calculates the supplements of a shift without checking the rules.</summary>
    /// <param name="jurisdiction">The jurisdiction of the roster.</param>
    /// <param name="shift">The shift.</param>
    /// <returns>The breakdown.</returns>
    public static RosterSurcharges SurchargesOnly(string jurisdiction, RosterPlannedShift shift) =>
        RosterLaborStrategies.For(jurisdiction).CalculateSurcharges(shift, regularNightWork: false);

    /// <summary>Checks a candidate shift.</summary>
    /// <param name="jurisdiction">The jurisdiction of the roster.</param>
    /// <param name="candidate">The candidate shift.</param>
    /// <param name="requiredSkillId">The skill the shift requires, or null.</param>
    /// <param name="excludeAssignmentIds">Stored shifts to leave out, for example the ones about to change hands.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<RosterComplianceReport> ValidateAsync(
        string jurisdiction,
        RosterPlannedShift candidate,
        Guid? requiredSkillId,
        IReadOnlyCollection<Guid>? excludeAssignmentIds,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return ValidateCoreAsync(jurisdiction, candidate, requiredSkillId, excludeAssignmentIds, cancellationToken);
    }

    private static List<RosterIssue> ContractIssues(string jurisdiction, RosterPlannedShift candidate, IReadOnlyList<RosterPlannedShift> others, decimal weeklyHours)
    {
        var monday = RosterZones.WeekStart(jurisdiction, candidate.StartAt);
        var weekStart = RosterZones.StartOfDayUtc(jurisdiction, monday);
        var weekEnd = RosterZones.StartOfDayUtc(jurisdiction, monday.AddDays(7));
        var minutes = candidate.WorkedMinutes + others.Where(o => o.StartAt >= weekStart && o.StartAt < weekEnd).Sum(o => o.WorkedMinutes);
        var exceeded = weeklyHours > 0 && minutes > weeklyHours * 60;
        return exceeded ? [WeeklyHoursExceeded(monday, minutes, weeklyHours)] : [];
    }

    private static RosterIssue WeeklyHoursExceeded(DateOnly monday, int minutes, decimal weeklyHours) =>
        RosterIssue.Warning(
            "CONTRACT.WEEKLY_HOURS_EXCEEDED",
            ("scheduled_hours", Math.Round(minutes / 60m, 2, MidpointRounding.AwayFromZero)),
            ("contract_hours", Math.Round(weeklyHours, 2, MidpointRounding.AwayFromZero)),
            ("week_start", monday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));

    private static decimal Price(RosterSurcharges shift, decimal hourlyCost)
    {
        var baseCost = shift.WorkedMinutes / 60m * hourlyCost;
        var night = shift.NightMinutes / 60m * hourlyCost * (shift.NightWageSurchargePercent ?? 0m) / 100m;
        var compensation = shift.NightTimeCompensationMinutes / 60m * hourlyCost;
        var restDay = Math.Max(
            shift.SundayMinutes / 60m * hourlyCost * (shift.SundayWageSurchargePercent ?? 0m) / 100m,
            shift.HolidayMinutes / 60m * hourlyCost * (shift.HolidayWageSurchargePercent ?? 0m) / 100m);
        var onCall = shift.OnCallMinutes / 60m * hourlyCost * (shift.OnCallWageSurchargePercent ?? 0m) / 100m;
        return Math.Round(baseCost + night + compensation + restDay + onCall, 2, MidpointRounding.AwayFromZero);
    }

    private static RosterPlannedShift Planned(RosterShiftAssignment assignment, Guid employeeId, RosterShiftTemplate? template) =>
        new(assignment.Id, employeeId, assignment.StartAt, assignment.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);

    private async Task<RosterComplianceReport> ValidateCoreAsync(
        string jurisdiction,
        RosterPlannedShift candidate,
        Guid? requiredSkillId,
        IReadOnlyCollection<Guid>? excludeAssignmentIds,
        CancellationToken cancellationToken)
    {
        var strategy = RosterLaborStrategies.For(jurisdiction);
        var firstDay = RosterZones.LocalDay(jurisdiction, candidate.StartAt);
        var lastDay = RosterZones.LocalDay(jurisdiction, candidate.EndAt);
        var others = await OtherShiftsAsync(candidate, excludeAssignmentIds, cancellationToken).ConfigureAwait(false);
        var profiles = await directory.ProfilesForAsync([candidate.EmployeeId], firstDay, cancellationToken).ConfigureAwait(false);
        var profile = profiles.GetValueOrDefault(candidate.EmployeeId);
        var issues = new List<RosterIssue>();
        issues.AddRange(others.Where(candidate.Overlaps).Select(o => RosterIssue.Blocking("SCHEDULE.OVERLAP", ("conflicting_assignment_id", o.AssignmentId))));
        issues.AddRange(await absences.LeaveIssuesAsync(candidate.EmployeeId, firstDay, lastDay, cancellationToken).ConfigureAwait(false));
        if (profile is null)
        {
            issues.Add(RosterIssue.Blocking("CONTRACT.NOT_FOUND", ("date", firstDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))));
        }
        else
        {
            issues.AddRange(ContractIssues(jurisdiction, candidate, others, profile.WeeklyHours));
            if (requiredSkillId is { } skill && !profile.SkillIds.Contains(skill))
            {
                issues.Add(RosterIssue.Blocking("SKILL.MISSING", ("required_skill_id", skill)));
            }
        }

        issues.AddRange(await absences.CertificationIssuesAsync(candidate.EmployeeId, firstDay, cancellationToken).ConfigureAwait(false));
        var regularNight = profile?.RegularNightWork ?? false;
        issues.AddRange(strategy.Validate(candidate, others, regularNight));
        var surcharges = strategy.CalculateSurcharges(candidate, regularNight);
        return new RosterComplianceReport(issues, surcharges, Price(surcharges, profile?.HourlyCost ?? 0m));
    }

    private async Task<IReadOnlyList<RosterPlannedShift>> OtherShiftsAsync(RosterPlannedShift candidate, IReadOnlyCollection<Guid>? excludeAssignmentIds, CancellationToken cancellationToken)
    {
        var excluded = new HashSet<Guid>(excludeAssignmentIds ?? []);
        if (candidate.AssignmentId is { } own)
        {
            _ = excluded.Add(own);
        }

        var employeeId = candidate.EmployeeId;
        var from = candidate.StartAt.AddDays(-NeighbourDays);
        var to = candidate.EndAt.AddDays(NeighbourDays);
        var found = (await assignments.ListAsync(x => x.EmployeeId == employeeId && x.EndAt > from && x.StartAt < to, cancellationToken).ConfigureAwait(false))
            .Where(x => !excluded.Contains(x.Id))
            .ToList();
        var templateIds = found.Select(x => x.ShiftTemplateId).Distinct().ToList();
        var kinds = (await templates.ListAsync(x => templateIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return [.. found.Select(x => Planned(x, employeeId, kinds.GetValueOrDefault(x.ShiftTemplateId)))];
    }
}
