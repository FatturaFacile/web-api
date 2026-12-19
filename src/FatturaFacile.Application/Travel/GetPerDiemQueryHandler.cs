// <copyright file="GetPerDiemQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="GetPerDiemQuery"/>.</summary>
/// <param name="access">The trip access.</param>
/// <param name="perDiem">The per-diem service.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPerDiemQueryHandler(TravelTripAccess access, TravelPerDiemService perDiem, TravelTripPresenter presenter)
    : IRequestHandler<GetPerDiemQuery, TravelPerDiemResultDto>
{
    /// <inheritdoc/>
    public Task<TravelPerDiemResultDto> Handle(GetPerDiemQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelPerDiemResultDto> HandleCoreAsync(GetPerDiemQuery request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        return presenter.PresentPerDiem(trip, await perDiem.ListAsync(trip.Id, cancellationToken).ConfigureAwait(false));
    }
}
