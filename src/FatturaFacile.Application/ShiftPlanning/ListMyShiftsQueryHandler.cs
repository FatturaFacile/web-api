// <copyright file="ListMyShiftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="ListMyShiftsQuery"/>. The employee sees the tags of the supplements, never the cost of a shift.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
public sealed class ListMyShiftsQueryHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    RosterActors actors,
    RosterPresenter presenter,
    IDateTimeProvider clock)
    : IRequestHandler<ListMyShiftsQuery, IReadOnlyList<RosterAssignmentDto>>
{
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<RosterAssignmentDto>> Handle(ListMyShiftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<RosterAssignmentDto>> HandleCoreAsync(ListMyShiftsQuery request, CancellationToken cancellationToken)
    {
        var (from, to) = RosterWindow.Resolve(request.From, request.To, DateOnly.FromDateTime(clock.UtcNow));
        var employeeId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var visible = (await periods.ListAsync(p => RosterStatuses.VisibleToEmployees.Contains(p.Status) && p.EndDate >= from && p.StartDate <= to, cancellationToken).ConfigureAwait(false))
            .Select(p => p.Id)
            .ToList();
        var found = await assignments.ListAsync(a => a.EmployeeId == employeeId && a.ShiftDate >= from && a.ShiftDate <= to && visible.Contains(a.RosterSchedulePeriodId), cancellationToken).ConfigureAwait(false);
        var rows = found.OrderBy(a => a.StartAt).ThenBy(a => a.Id).Take(Limit).ToList();
        var kinds = await presenter.TemplatesAsync(rows.Select(r => r.ShiftTemplateId), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(r => RosterPresenter.ViewOf(r, kinds.GetValueOrDefault(r.ShiftTemplateId), includeCost: false))];
    }
}
