// <copyright file="GetChildcareStaffHoursQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Sums the hours of the staff.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="shifts">The staff shifts.</param>
/// <param name="users">The users.</param>
public sealed class GetChildcareStaffHoursQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareStaffShift> shifts,
    IUserDirectory users)
    : IRequestHandler<GetChildcareStaffHoursQuery, IReadOnlyList<ChildcareStaffHoursDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareStaffHoursDto>> Handle(GetChildcareStaffHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareStaffHoursDto>> HandleCoreAsync(GetChildcareStaffHoursQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        _ = ChildcareClock.TryParseMonth(request.Month, out var start);
        var end = start.AddMonths(1).AddDays(-1);
        var found = await shifts.ListAsync(s => s.Date >= start && s.Date <= end, cancellationToken).ConfigureAwait(false);
        List<ChildcareStaffHoursDto> rows = [];
        foreach (var member in found.GroupBy(s => s.UserId))
        {
            var user = await users.FindAsync(member.Key, cancellationToken).ConfigureAwait(false);
            var minutes = member.Sum(s => Math.Max(0, (int)(s.EndsAt.ToTimeSpan() - s.StartsAt.ToTimeSpan()).TotalMinutes - s.BreakMinutes));
            rows.Add(new ChildcareStaffHoursDto(member.Key, user?.Name, member.Count(), minutes));
        }

        return [.. rows.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.UserId)];
    }
}
