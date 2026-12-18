// <copyright file="GetGeofenceSiteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="GetGeofenceSiteQuery"/>.</summary>
/// <param name="book">The sites.</param>
/// <param name="views">The views.</param>
public sealed class GetGeofenceSiteQueryHandler(GeofenceSiteBook book, AttendanceViews views) : IRequestHandler<GetGeofenceSiteQuery, AttSiteDto>
{
    /// <inheritdoc/>
    public Task<AttSiteDto> Handle(GetGeofenceSiteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttSiteDto> HandleCoreAsync(GetGeofenceSiteQuery request, CancellationToken cancellationToken) =>
        views.Site(await book.FindAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
