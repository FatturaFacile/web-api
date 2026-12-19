// <copyright file="DeleteMileageClaimCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="DeleteMileageClaimCommand"/>.</summary>
/// <param name="claims">The mileage claims.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMileageClaimCommandHandler(IRepository<TravelMileageClaim> claims, TravelTripAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMileageClaimCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteMileageClaimCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteMileageClaimCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var claim = await claims.GetByIdAsync(request.ClaimId, cancellationToken).ConfigureAwait(false);
        if (claim is null || claim.TripId != trip.Id)
        {
            throw TravelErrors.MileageClaimNotFound();
        }

        claims.Remove(claim);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
