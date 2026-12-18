// <copyright file="UpdateGeofenceSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="UpdateGeofenceSiteCommand"/>.</summary>
/// <param name="book">The sites.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateGeofenceSiteCommandHandler(GeofenceSiteBook book, IRepository<AttGeofenceSite> sites, AttendanceViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateGeofenceSiteCommand, AttSiteDto>
{
    /// <inheritdoc/>
    public Task<AttSiteDto> Handle(UpdateGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttSiteDto> HandleCoreAsync(UpdateGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        var site = await book.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        GeofenceSiteBook.Fill(site, request.Fields);
        await book.EnsureCodeFreeAsync(site.Code, site.Id, cancellationToken).ConfigureAwait(false);
        sites.Update(site);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.Site(site);
    }
}
