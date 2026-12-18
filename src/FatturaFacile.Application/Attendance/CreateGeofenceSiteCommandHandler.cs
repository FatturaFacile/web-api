// <copyright file="CreateGeofenceSiteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="CreateGeofenceSiteCommand"/>.</summary>
/// <param name="book">The sites.</param>
/// <param name="sites">The geofence sites.</param>
/// <param name="views">The views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGeofenceSiteCommandHandler(GeofenceSiteBook book, IRepository<AttGeofenceSite> sites, AttendanceViews views, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateGeofenceSiteCommand, AttSiteDto>
{
    /// <inheritdoc/>
    public Task<AttSiteDto> Handle(CreateGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttSiteDto> HandleCoreAsync(CreateGeofenceSiteCommand request, CancellationToken cancellationToken)
    {
        var site = new AttGeofenceSite();
        GeofenceSiteBook.Fill(site, request.Fields);
        await book.EnsureCodeFreeAsync(site.Code, except: null, cancellationToken).ConfigureAwait(false);
        await sites.AddAsync(site, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return views.Site(site);
    }
}
