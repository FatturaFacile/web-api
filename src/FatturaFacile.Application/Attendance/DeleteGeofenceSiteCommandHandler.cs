// <copyright file="DeleteGeofenceSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="DeleteGeofenceSiteCommand"/>: the site is archived, so its terminal token stops working with it.</summary>
/// <param name="book">The sites.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGeofenceSiteCommandHandler(GeofenceSiteBook book, IRepository<AttGeofenceSite> sites, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteGeofenceSiteCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        var site = await book.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        sites.Remove(site);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
