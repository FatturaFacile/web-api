// <copyright file="GetMyShiftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Handles <see cref="GetMyShiftsQuery"/>: employee self-service, limited to the shifts of the signed-in user.</summary>
/// <param name="actors">The actors.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="types">The shift types.</param>
public sealed class GetMyShiftsQueryHandler(TimeActors actors, IRepository<HrEmployeeRecord> employees, IRepository<Shift> shifts, IRepository<ShiftType> types)
    : IRequestHandler<GetMyShiftsQuery, IReadOnlyList<ShiftCellDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ShiftCellDto>> Handle(GetMyShiftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ShiftCellDto Cell(Shift shift, ShiftType? type) => new()
    {
        Id = shift.Id,
        WorkDate = shift.WorkDate,
        ShiftTypeId = shift.ShiftTypeId,
        Code = type?.Code,
        Name = type?.Name,
        Category = type?.Category,
        StartsAt = shift.StartsAt is { } start ? TimeClock.Format(start) : null,
        EndsAt = shift.EndsAt is { } end ? TimeClock.Format(end) : null,
        BreakMinutes = shift.BreakMinutes,
        PlannedMinutes = shift.PlannedMinutes,
        Status = shift.Status,
        Source = shift.Source,
    };

    private async Task<IReadOnlyList<ShiftCellDto>> HandleCoreAsync(GetMyShiftsQuery request, CancellationToken cancellationToken)
    {
        var userId = actors.RequireUserId();
        var (from, to) = (request.From!.Value, request.To!.Value);
        var mine = (await employees.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToList();
        if (mine.Count == 0)
        {
            return [];
        }

        var found = await shifts.ListAsync(x => x.Status == ShiftStatuses.Published && mine.Contains(x.EmployeeId) && x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var kinds = (await types.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return [.. found.OrderBy(x => x.WorkDate).ThenBy(x => x.StartsAt).ThenBy(x => x.Id).Select(x => Cell(x, kinds.GetValueOrDefault(x.ShiftTypeId)))];
    }
}
