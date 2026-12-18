// <copyright file="ListGeofenceSitesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>Handles <see cref="ListGeofenceSitesQuery"/>.</summary>
/// <param name="sites">The geofence sites.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="views">The views.</param>
public sealed class ListGeofenceSitesQueryHandler(IRepository<AttGeofenceSite> sites, IGridQuery gridQuery, AttendanceViews views)
    : IRequestHandler<ListGeofenceSitesQuery, GridResult<AttSiteDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AttSiteDto>> Handle(ListGeofenceSitesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private async Task<GridResult<AttSiteDto>> HandleCoreAsync(ListGeofenceSitesQuery request, CancellationToken cancellationToken)
    {
        var query = sites.Query();
        if (request.IsActive is { } active)
        {
            query = query.Where(s => s.IsActive == active);
        }

        if (!string.IsNullOrWhiteSpace(request.CountryCode))
        {
            var country = request.CountryCode.Trim().ToUpperInvariant();
            query = query.Where(s => s.CountryCode == country);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var text = request.Search.Trim().ToLowerInvariant();
            query = query.Where(s => s.Name.ToLower().Contains(text) || s.Code.ToLower().Contains(text));
        }

        var result = await gridQuery.ExecuteAsync(query.OrderBy(s => s.Name).ThenBy(s => s.Id), AttListing.Sites, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(views.Site);
    }
}
