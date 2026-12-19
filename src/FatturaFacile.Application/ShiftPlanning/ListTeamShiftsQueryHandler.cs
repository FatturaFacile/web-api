// <copyright file="ListTeamShiftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListTeamShiftsQuery"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="actors">The actors.</param>
/// <param name="directory">The employee directory.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
public sealed class ListTeamShiftsQueryHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    RosterActors actors,
    RosterEmployeeDirectory directory,
    RosterPresenter presenter,
    IDateTimeProvider clock)
    : IRequestHandler<ListTeamShiftsQuery, IReadOnlyList<RosterTeamShiftDto>>
{
    private const int Limit = 500;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterTeamShiftDto>> Handle(ListTeamShiftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RosterTeamShiftDto>> HandleCoreAsync(ListTeamShiftsQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = RosterWindow.Resolve(request.From, request.To, DateOnly.FromDateTime(clock.UtcNow));
        var me = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var visible = (await periods.ListAsync(p => RosterStatuses.VisibleToEmployees.Contains(p.Status) && p.EndDate >= from && p.StartDate <= to, cancellationToken).ConfigureAwait(false))
            .Select(p => p.Id)
            .ToList();
        var inWindow = await assignments.ListAsync(a => a.ShiftDate >= from && a.ShiftDate <= to && visible.Contains(a.RosterSchedulePeriodId), cancellationToken).ConfigureAwait(false);
        var shared = inWindow.Where(a => a.EmployeeId == me).Select(a => a.RosterSchedulePeriodId).ToHashSet();
        var team = inWindow
            .Where(a => shared.Contains(a.RosterSchedulePeriodId) && a.EmployeeId is not null && a.EmployeeId != me)
            .OrderBy(a => a.StartAt)
            .ThenBy(a => a.Id)
            .Take(Limit)
            .ToList();
        if (team.Count == 0)
        {
            return [];
        }

        var names = await directory.NamesAsync([.. team.Select(a => a.EmployeeId!.Value)], cancellationToken).ConfigureAwait(false);
        var kinds = await presenter.TemplatesAsync(team.Select(a => a.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. team.Select(a => new RosterTeamShiftDto
            {
                Id = a.Id,
                EmployeeId = a.EmployeeId,
                EmployeeName = names.GetValueOrDefault(a.EmployeeId!.Value),
                ShiftDate = a.ShiftDate,
                Template = kinds.GetValueOrDefault(a.ShiftTemplateId) is { } t
                    ? new RosterTeamTemplateDto { Code = t.Code, Name = RosterJson.ReadNames(t.NameJson), ColorHex = t.ColorHex }
                    : null,
                StartAt = DateTime.SpecifyKind(a.StartAt, DateTimeKind.Utc),
                EndAt = DateTime.SpecifyKind(a.EndAt, DateTimeKind.Utc),
                Tags = RosterJson.ReadSurcharges(a.SurchargeBreakdownJson).Tags,
            }),
        ];
    }
}
