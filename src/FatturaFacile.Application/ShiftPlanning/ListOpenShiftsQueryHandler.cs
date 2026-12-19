// <copyright file="ListOpenShiftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListOpenShiftsQuery"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="validator">The compliance validator.</param>
/// <param name="clock">The clock.</param>
public sealed class ListOpenShiftsQueryHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    RosterActors actors,
    RosterPresenter presenter,
    RosterComplianceValidator validator,
    IDateTimeProvider clock)
    : IRequestHandler<ListOpenShiftsQuery, IReadOnlyList<RosterAssignmentDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterAssignmentDto>> Handle(ListOpenShiftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RosterAssignmentDto>> HandleCoreAsync(ListOpenShiftsQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var (from, to) = RosterWindow.Resolve(request.From, request.To, DateOnly.FromDateTime(now));
        var employeeId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var published = (await periods.ListAsync(p => p.Status == RosterStatuses.Published && p.EndDate >= from && p.StartDate <= to, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Id);
        var ids = published.Keys.ToList();
        var found = await assignments.ListAsync(a => a.EmployeeId == null && a.ShiftDate >= from && a.ShiftDate <= to && ids.Contains(a.RosterSchedulePeriodId), cancellationToken).ConfigureAwait(false);
        var rows = found.Where(a => a.StartAt > now).OrderBy(a => a.StartAt).ThenBy(a => a.Id).Take(Limit).ToList();
        var kinds = await presenter.TemplatesAsync(rows.Select(r => r.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        var open = new List<RosterAssignmentDto>();
        foreach (var row in rows)
        {
            var template = kinds.GetValueOrDefault(row.ShiftTemplateId);
            var planned = new RosterPlannedShift(row.Id, employeeId, row.StartAt, row.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);
            var report = await validator.ValidateAsync(published[row.RosterSchedulePeriodId].Jurisdiction, planned, row.RequiredRoleOrSkillId, excludeAssignmentIds: null, cancellationToken).ConfigureAwait(false);
            if (!report.HasBlocking)
            {
                open.Add(RosterPresenter.ViewOf(row, template, includeCost: false) with
                {
                    EstimatedLaborCost = report.EstimatedLaborCost,
                    ClaimWarnings = report.WarningIssues(),
                });
            }
        }

        return open;
    }
}
