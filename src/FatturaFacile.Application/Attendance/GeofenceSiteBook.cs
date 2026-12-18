// <copyright file="GeofenceSiteBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Finds and fills geofence sites.</summary>
/// <param name="sites">The geofence sites.</param>
public sealed class GeofenceSiteBook(IRepository<AttGeofenceSite> sites)
{
    /// <summary>Copies the fields that were sent to a site.</summary>
    /// <param name="site">The site.</param>
    /// <param name="fields">The fields.</param>
    public static void Fill(AttGeofenceSite site, GeofenceSiteFields fields)
    {
        ArgumentNullException.ThrowIfNull(site);
        ArgumentNullException.ThrowIfNull(fields);
        site.Name = fields.Name.Or(fallback: null) ?? site.Name;
        site.Code = fields.Code.Or(fallback: null) ?? site.Code;
        if (fields.Address.HasValue)
        {
            site.Address = fields.Address.Value;
        }

        site.CountryCode = fields.CountryCode.Or(fallback: null) ?? site.CountryCode;
        site.Latitude = fields.Latitude.Or(fallback: null) ?? site.Latitude;
        site.Longitude = fields.Longitude.Or(fallback: null) ?? site.Longitude;
        site.RadiusMeters = fields.RadiusMeters.Or(fallback: null) ?? site.RadiusMeters;
        if (fields.AllowedWifiSsids.HasValue)
        {
            var names = (fields.AllowedWifiSsids.Value ?? []).Select(n => n.Trim()).Where(n => n.Length > 0).Distinct(StringComparer.Ordinal).ToList();
            site.AllowedWifiSsids = names.Count == 0 ? null : string.Join('\n', names);
        }

        site.IsActive = fields.IsActive.Or(fallback: null) ?? site.IsActive;
    }

    /// <summary>Finds a site.</summary>
    /// <param name="id">The site to find.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The geofence site that was found.</returns>
    /// <exception cref="EntityNotFoundException">The site does not exist.</exception>
    public async Task<AttGeofenceSite> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await sites.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AttErrors.SiteNotFound();

    /// <summary>Refuses a code that another site uses.</summary>
    /// <param name="code">The code.</param>
    /// <param name="except">The site being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">Another site uses the code.</exception>
    public async Task EnsureCodeFreeAsync(string code, Guid? except, CancellationToken cancellationToken)
    {
        if (await sites.AnyAsync(s => s.Code == code && s.Id != except, cancellationToken).ConfigureAwait(false))
        {
            throw AttErrors.SiteCodeTaken();
        }
    }
}
