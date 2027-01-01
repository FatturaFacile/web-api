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
    public async Task<GridPagedResult<RtiPickupDto>> Handle(ListRtiPickupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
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

    /// <inheritdoc/>
    public async Task<RtiPickupDto> Handle(GetRtiPickupQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return await ViewAsync(await FindAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<RtiPickupDto> Handle(CreateRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = request.Input;
        return service.CreateAsync(input.CounterpartyType!, input.CounterpartyId!.Value, input, "internal", cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<RtiPickupDto> Handle(ScheduleRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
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

    /// <inheritdoc/>
    public async Task<RtiPickupDto> Handle(CompleteRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var pickup = await OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        pickup.Status = RtiVocabulary.Completed;
        pickup.CompletedAt = clock.UtcNow;
        requests.Update(pickup);
        return await ViewAsync(pickup, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<RtiPickupDto> Handle(CancelRtiPickupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var pickup = await OpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        pickup.Status = RtiVocabulary.Cancelled;
        requests.Update(pickup);
        return await ViewAsync(pickup, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RtiPickupRequest> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RtiViolations.NotFound("PICKUP_NOT_FOUND");

    private async Task<RtiPickupRequest> OpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var pickup = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        return pickup.Status is RtiVocabulary.Pending or RtiVocabulary.ScheduledOnRoute
            ? pickup
            : throw RtiViolations.Rule("PICKUP_NOT_OPEN", ("status", pickup.Status));
    }

    private async Task<RtiPickupDto> ViewAsync(RtiPickupRequest pickup, CancellationToken cancellationToken)
    {
        var names = await views.NamesAsync([pickup.CounterpartyId], cancellationToken).ConfigureAwait(false);
        return RtiPickupService.View(pickup, names.GetValueOrDefault(pickup.CounterpartyId));
    }
}
