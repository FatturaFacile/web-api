// <copyright file="DeleteLegCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="DeleteLegCommand"/>.</summary>
/// <param name="legs">The legs.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteLegCommandHandler(IRepository<TravelLeg> legs, TravelTripAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLegCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteLegCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteLegCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var leg = await legs.GetByIdAsync(request.LegId, cancellationToken).ConfigureAwait(false);
        if (leg is null || leg.TripId != trip.Id)
        {
            throw TravelErrors.LegNotFound();
        }

        legs.Remove(leg);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
