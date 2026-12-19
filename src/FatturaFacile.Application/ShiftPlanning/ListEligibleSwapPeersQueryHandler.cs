// <copyright file="ListEligibleSwapPeersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListEligibleSwapPeersQuery"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="actors">The actors.</param>
/// <param name="directory">The employee directory.</param>
/// <param name="validator">The compliance validator.</param>
/// <param name="clock">The clock.</param>
public sealed class ListEligibleSwapPeersQueryHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    RosterActors actors,
    RosterEmployeeDirectory directory,
    RosterComplianceValidator validator,
    IDateTimeProvider clock)
    : IRequestHandler<ListEligibleSwapPeersQuery, IReadOnlyList<RosterEligiblePeerDto>>
{
    private const int CandidateLimit = 50;
    private const int ShiftsPerPeer = 10;
    private const int ShiftHorizonDays = 60;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterEligiblePeerDto>> Handle(ListEligibleSwapPeersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RosterEligiblePeerDto>> HandleCoreAsync(ListEligibleSwapPeersQuery request, CancellationToken cancellationToken)
    {
        var employeeId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var assignment = await assignments.GetByIdAsync(request.AssignmentId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.AssignmentNotFound();
        if (assignment.EmployeeId != employeeId)
        {
            throw RosterErrors.NotYourShift();
        }

        var period = await periods.GetByIdAsync(assignment.RosterSchedulePeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNeedsPublished();
        }

        var template = await templates.GetByIdAsync(assignment.ShiftTemplateId, cancellationToken).ConfigureAwait(false);
        var candidates = (await directory.EmployeesWithSkillAsync(assignment.RequiredRoleOrSkillId, assignment.ShiftDate, cancellationToken).ConfigureAwait(false))
            .Where(id => id != employeeId)
            .Take(CandidateLimit)
            .ToList();
        var profiles = await directory.ProfilesForAsync(candidates, assignment.ShiftDate, cancellationToken).ConfigureAwait(false);
        var peers = new List<RosterEligiblePeerDto>();
        foreach (var candidateId in candidates)
        {
            if (!profiles.TryGetValue(candidateId, out var profile))
            {
                continue;
            }

            var planned = new RosterPlannedShift(assignment.Id, candidateId, assignment.StartAt, assignment.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);
            var report = await validator.ValidateAsync(period.Jurisdiction, planned, assignment.RequiredRoleOrSkillId, [assignment.Id], cancellationToken).ConfigureAwait(false);
            if (!report.HasBlocking)
            {
                peers.Add(new RosterEligiblePeerDto
                {
                    EmployeeId = candidateId,
                    Name = profile.FullName,
                    Warnings = report.WarningIssues(),
                    Shifts = await UpcomingShiftsAsync(candidateId, cancellationToken).ConfigureAwait(false),
                });
            }
        }

        return [.. peers.OrderBy(p => p.Warnings.Count).ThenBy(p => p.Name, StringComparer.Ordinal)];
    }

    private async Task<IReadOnlyList<RosterPeerShiftDto>> UpcomingShiftsAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var horizon = now.AddDays(ShiftHorizonDays);
        var upcoming = (await assignments.ListAsync(a => a.EmployeeId == employeeId && a.StartAt > now && a.StartAt < horizon, cancellationToken).ConfigureAwait(false))
            .OrderBy(a => a.StartAt)
            .ThenBy(a => a.Id)
            .ToList();
        var periodIds = upcoming.Select(a => a.RosterSchedulePeriodId).Distinct().ToList();
        var published = (await periods.ListAsync(p => periodIds.Contains(p.Id) && p.Status == RosterStatuses.Published, cancellationToken).ConfigureAwait(false)).Select(p => p.Id).ToHashSet();
        var shifts = upcoming.Where(a => published.Contains(a.RosterSchedulePeriodId)).Take(ShiftsPerPeer).ToList();
        var templateIds = shifts.Select(s => s.ShiftTemplateId).Distinct().ToList();
        var codes = (await templates.ListAsync(t => templateIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Code);
        return
        [
            .. shifts.Select(s => new RosterPeerShiftDto
            {
                Id = s.Id,
                ShiftDate = s.ShiftDate,
                TemplateCode = codes.GetValueOrDefault(s.ShiftTemplateId),
                StartAt = DateTime.SpecifyKind(s.StartAt, DateTimeKind.Utc),
                EndAt = DateTime.SpecifyKind(s.EndAt, DateTimeKind.Utc),
            }),
        ];
    }
}
