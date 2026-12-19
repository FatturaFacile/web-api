// <copyright file="CreateTripCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="CreateTripCommand"/>.</summary>
/// <param name="trips">The trips.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenant">The current tenant.</param>
/// <param name="actors">The actors.</param>
/// <param name="numbers">The trip numbers.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTripCommandHandler(
    IRepository<TravelTrip> trips,
    IRepository<Tenant> tenants,
    ITenantProvider tenant,
    TravelActors actors,
    TravelNumbers numbers,
    TravelTripPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateTripCommand, TravelTripDto>
{
    /// <inheritdoc/>
    public Task<TravelTripDto> Handle(CreateTripCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelTripDto> HandleCoreAsync(CreateTripCommand request, CancellationToken cancellationToken)
    {
        await actors.EnsureMemberAsync(cancellationToken).ConfigureAwait(false);
        var me = actors.RequireUserId();
        var employee = request.UserId ?? me;
        if (request.UserId is { } requested && !await actors.IsMemberAsync(requested, cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.EmployeeNotMember();
        }

        if (employee != me && !await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.OwnTripOnly();
        }

        var jurisdiction = request.RateJurisdiction ?? await TenantJurisdictionAsync(cancellationToken).ConfigureAwait(false);
        var budget = TravelRules.Money(request.EstimatedBudget ?? 0m);
        var advance = TravelRules.Money(request.AdvanceAmount ?? 0m);
        if (advance > budget)
        {
            throw TravelErrors.AdvanceExceedsBudget();
        }

        var trip = new TravelTrip
        {
            Number = await numbers.NextAsync(cancellationToken).ConfigureAwait(false),
            UserId = employee,
            Purpose = request.Purpose!.Trim(),
            DestinationCity = request.DestinationCity!.Trim(),
            DestinationCountry = request.DestinationCountry!.Trim().ToUpperInvariant(),
            StartDate = request.StartDate!.Value,
            EndDate = request.EndDate!.Value,
            DepartureTime = string.IsNullOrEmpty(request.DepartureTime) ? null : request.DepartureTime,
            ReturnTime = string.IsNullOrEmpty(request.ReturnTime) ? null : request.ReturnTime,
            Currency = request.Currency ?? TravelJurisdictions.CurrencyOf(jurisdiction),
            RateJurisdiction = jurisdiction,
            EstimatedBudget = budget,
            AdvanceAmount = advance,
            Status = TravelTripStatuses.Draft,
        };
        await trips.AddAsync(trip, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var names = await presenter.NamesAsync([employee], cancellationToken).ConfigureAwait(false);
        return presenter.Present(trip, names, detail: false);
    }

    private async Task<string> TenantJurisdictionAsync(CancellationToken cancellationToken)
    {
        var current = tenant.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return current is not null && TravelJurisdictions.All.Contains(current.Country, StringComparer.Ordinal) ? current.Country : TravelJurisdictions.Italy;
    }
}
