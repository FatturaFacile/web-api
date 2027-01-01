// <copyright file="RtiPickupHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>The pickup requests seen by the office.</summary>
/// <param name="requests">Pickup requests of the company.</param>
/// <param name="service">Service doing the work.</param>
/// <param name="views">Builds the read models.</param>
/// <param name="executor">Runs the queries.</param>
/// <param name="calendar">Calendar of the company.</param>
/// <param name="clock">Supplies the current time.</param>
public sealed class RtiPickupHandlers(
    IRepository<RtiPickupRequest> requests,
    RtiPickupService service,
    RtiViews views,
    IQueryExecutor executor,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
    : IRequestHandler<ListRtiPickupsQuery, GridPagedResult<RtiPickupDto>>,
    IRequestHandler<GetRtiPickupQuery, RtiPickupDto>,
    IRequestHandler<CreateRtiPickupCommand, RtiPickupDto>,
    IRequestHandler<ScheduleRtiPickupCommand, RtiPickupDto>,
    IRequestHandler<CompleteRtiPickupCommand, RtiPickupDto>,
    IRequestHandler<CancelRtiPickupCommand, RtiPickupDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RtiPickupDto>> Handle(ListRtiPickupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(GetRtiPickupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(CreateRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = request.Input;
        return service.CreateAsync(input.CounterpartyType!, input.CounterpartyId!.Value, input, "internal", cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(ScheduleRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(CompleteRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(CancelRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RtiPickupRequest> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("PICKUP_NOT_FOUND");

    private async Task<RtiPickupRequest> OpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var pickup = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        return RtiVocabulary.Among(pickup.Status, RtiVocabulary.Pending, RtiVocabulary.ScheduledOnRoute)
            ? pickup
            : throw RtiViolations.Rule("PICKUP_NOT_OPEN", ("status", pickup.Status));
    }

    private async Task<RtiPickupDto> ViewAsync(RtiPickupRequest pickup, CancellationToken cancellationToken)
    {
        var names = await views.NamesAsync([pickup.CounterpartyId], cancellationToken).ConfigureAwait(false);
        return RtiPickupService.View(pickup, names.GetValueOrDefault(pickup.CounterpartyId));
    }

    private async Task<GridPagedResult<RtiPickupDto>> HandleCoreAsync(ListRtiPickupsQuery request, CancellationToken cancellationToken)
    {
        var query = requests.Query();
        if (!string.IsNullOrEmpty(request.Status))
        {
            query = query.Where(r => r.Status == request.Status);
        }

        if (request.OpenOnly == true)
        {
            query = query.Where(r => r.Status == RtiVocabulary.Pending || r.Status == RtiVocabulary.ScheduledOnRoute);
        }

        if (!string.IsNullOrEmpty(request.CounterpartyType))
        {
            query = query.Where(r => r.CounterpartyType == request.CounterpartyType);
        }

        if (request.CounterpartyId is { } party)
        {
            query = query.Where(r => r.CounterpartyId == party);
        }

        var ids = await executor.ToListAsync(query.Select(r => r.CounterpartyId).Distinct(), cancellationToken).ConfigureAwait(false);
        var names = await views.NamesAsync(ids, cancellationToken).ConfigureAwait(false);
        return await views.PageAsync(
            query.OrderBy(r => r.RequestedPickupDate).ThenBy(r => r.RequestNumber),
            request.Page,
            request.PerPage,
            r => RtiPickupService.View(r, names.GetValueOrDefault(r.CounterpartyId)),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiPickupDto> HandleCoreAsync(GetRtiPickupQuery request, CancellationToken cancellationToken) =>
        await ViewAsync(await FindAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<RtiPickupDto> HandleCoreAsync(ScheduleRtiPickupCommand request, CancellationToken cancellationToken)
    {
        if (request.Input.ScheduledFor < await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("scheduled_for", "The date must be today or later.");
        }

        var pickup = await OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        pickup.Status = RtiVocabulary.ScheduledOnRoute;
        pickup.ScheduledFor = request.Input.ScheduledFor;
        pickup.RouteReference = request.Input.RouteReference;
        requests.Update(pickup);
        return await ViewAsync(pickup, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiPickupDto> HandleCoreAsync(CompleteRtiPickupCommand request, CancellationToken cancellationToken)
    {
        var pickup = await OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        pickup.Status = RtiVocabulary.Completed;
        pickup.CompletedAt = clock.UtcNow;
        requests.Update(pickup);
        return await ViewAsync(pickup, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiPickupDto> HandleCoreAsync(CancelRtiPickupCommand request, CancellationToken cancellationToken)
    {
        var pickup = await OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        pickup.Status = RtiVocabulary.Cancelled;
        requests.Update(pickup);
        return await ViewAsync(pickup, cancellationToken).ConfigureAwait(false);
    }
}
