// <copyright file="ListActiveSitesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ListActiveSitesQuery"/>.</summary>
/// <param name="sites">The geofence sites.</param>
/// <param name="views">The views.</param>
public sealed class ListActiveSitesQueryHandler(IRepository<AttGeofenceSite> sites, AttendanceViews views)
    : IRequestHandler<ListActiveSitesQuery, IReadOnlyList<AttSiteDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AttSiteDto>> Handle(ListActiveSitesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AttSiteDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = await sites.ListAsync(s => s.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. active.OrderBy(s => s.Name, StringComparer.Ordinal).Select(views.Site)];
    }
}
