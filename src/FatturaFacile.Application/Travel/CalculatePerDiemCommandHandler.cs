// <copyright file="CalculatePerDiemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="CalculatePerDiemCommand"/>.</summary>
/// <param name="access">The trip access.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CalculatePerDiemCommandHandler(TravelTripAccess access, TravelPerDiemService perDiem, TravelTripPresenter presenter, IUnitOfWork unitOfWork)
    : IRequestHandler<CalculatePerDiemCommand, TravelPerDiemResultDto>
{
    /// <inheritdoc/>
    public Task<TravelPerDiemResultDto> Handle(CalculatePerDiemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelPerDiemResultDto> HandleCoreAsync(CalculatePerDiemCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var provided = request.Days?.ToDictionary(
            d => d.Day!.Value,
            d => new TravelProvidedMeals(d.BreakfastProvided ?? false, d.LunchProvided ?? false, d.DinnerProvided ?? false, d.LodgingProvided ?? false));
        var days = await perDiem.CalculateAsync(trip, provided, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.PresentPerDiem(trip, days);
    }
}
