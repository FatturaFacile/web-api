// <copyright file="GetDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.DailyChecks;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Dashboard;

/// <summary>
/// Handles <see cref="GetDashboardQuery"/>: the slots of the day, the people on the course, the tickets of the day and the alerts of
/// the register measured from that day.
/// </summary>
/// <param name="availability">The availability engine.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="assets">The equipment.</param>
/// <param name="checks">The daily checks.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDashboardQueryHandler(
    SlotAvailability availability,
    IRepository<Ticket> tickets,
    IRepository<PpeAsset> assets,
    DailyCheckReader checks,
    IDateTimeProvider clock) : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    /// <inheritdoc/>
    public Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Date, cancellationToken);
    }

    private async Task<DashboardDto> HandleCoreAsync(string? date, CancellationToken cancellationToken)
    {
        var day = ParkDay.Resolve(date, clock);
        var slots = await availability.SlotsForAsync(day, cancellationToken).ConfigureAwait(false);
        var ofTheDay = await tickets.ListAsync(t => t.SlotDate == day, cancellationToken).ConfigureAwait(false);
        var register = await assets.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var (_, counts) = PpeAlertScanner.Scan(register, day);
        var check = await checks.ForDayAsync(day, cancellationToken).ConfigureAwait(false);
        var alerts = new DashboardAlertsDto(
            register.Count(a => string.Equals(a.Status, PpeStatuses.ExpiredBlocked, StringComparison.Ordinal)),
            counts.InspectionOverdue,
            counts.LifespanExpiring + counts.InspectionDueSoon,
            check is not null);
        return new DashboardDto(
            day,
            slots,
            ofTheDay.Where(t => string.Equals(t.Status, TicketStatuses.OnCourse, StringComparison.Ordinal)).Sum(t => t.Headcount),
            ofTheDay.Count,
            alerts,
            check is null ? null : DailyCheckDto.From(check));
    }
}
