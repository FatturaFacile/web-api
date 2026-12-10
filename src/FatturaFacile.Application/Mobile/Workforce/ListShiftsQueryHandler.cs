// <copyright file="ListShiftsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Handles <see cref="ListShiftsQuery"/>: the shifts of another employee need the attendance administration access (403).
/// </summary>
/// <param name="shifts">The shifts.</param>
/// <param name="sites">The work sites.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="user">The signed-in user.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class ListShiftsQueryHandler(
    IRepository<EmployeeShift> shifts,
    IRepository<WorkSite> sites,
    IModuleAccessGate gate,
    ICurrentUserService user,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<ListShiftsQuery, IReadOnlyList<ShiftDto>>
{
    private const int WeeksAhead = 3;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ShiftDto>> Handle(ListShiftsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime StartOfWeek(DateTime now)
    {
        var offset = ((int)now.DayOfWeek + 6) % 7;
        return now.Date.AddDays(-offset);
    }

    private async Task<IReadOnlyList<ShiftDto>> HandleCoreAsync(ListShiftsQuery request, CancellationToken cancellationToken)
    {
        var signedIn = user.UserId ?? throw new UnauthenticatedException();
        var employee = signedIn;
        if (request.UserId is { } other && other != signedIn)
        {
            if (!await gate.AllowsAsync(signedIn, tenant.TenantId, MobileModule.AttendanceAdmin, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
            {
                throw new ForbiddenAccessException("This action requires administrator rights.");
            }

            employee = other;
        }

        var weekStart = StartOfWeek(clock.UtcNow);
        var windowStart = request.From ?? weekStart;
        var windowEnd = request.To ?? weekStart.AddDays(7 * (WeeksAhead + 1)).AddTicks(-1);
        var rows = await shifts.ListAsync(s => s.UserId == employee && s.EndsAt >= windowStart && s.StartsAt <= windowEnd, cancellationToken).ConfigureAwait(false);
        var siteIds = rows.Where(s => s.WorkSiteId is not null).Select(s => s.WorkSiteId!.Value).Distinct().ToList();
        var places = siteIds.Count == 0
            ? []
            : (await sites.ListAsync(s => siteIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        return [.. rows.OrderBy(s => s.StartsAt).ThenBy(s => s.Id).Select(s => ShiftDto.From(s, s.WorkSiteId is { } id && places.TryGetValue(id, out var place) ? place : null))];
    }
}
