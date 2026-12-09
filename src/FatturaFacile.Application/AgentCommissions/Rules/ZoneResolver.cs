// <copyright file="ZoneResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// Maps a customer to the commission zones it belongs to, from the country of the contact and the province or canton of its
/// default address. A zone without regions covers its whole country; a zone without country covers everything.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses of the contacts.</param>
/// <param name="zones">The zones.</param>
public sealed class ZoneResolver(IRepository<Contact> contacts, IRepository<ContactAddress> addresses, IRepository<CommissionZone> zones)
{
    /// <summary>Gets the zones of a customer.</summary>
    /// <param name="contactId">The customer, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers of the matching active zones.</returns>
    public async Task<IReadOnlyList<Guid>> ZoneIdsForAsync(Guid? contactId, CancellationToken cancellationToken)
    {
        if (contactId is not { } id)
        {
            return [];
        }

        var country = (await contacts.ListAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault()?.Country;
        var address = (await addresses.ListAsync(a => a.ContactId == id, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(a => a.IsDefault)
            .ThenBy(a => string.Equals(a.Type, ContactAddressTypes.Billing, StringComparison.Ordinal) ? 0 : 1)
            .FirstOrDefault();
        var region = address?.StateCanton is null ? null : Normalise(address.StateCanton);
        var addressCountry = (address?.Country ?? country)?.ToUpperInvariant();
        var active = await zones.ListAsync(z => z.IsActive, cancellationToken).ConfigureAwait(false);
        return
        [
            .. active
                .Where(zone => Covers(zone, addressCountry, region))
                .OrderBy(zone => zone.Code, StringComparer.Ordinal)
                .Select(zone => zone.Id),
        ];
    }

    private static string Normalise(string code) => code.Trim().ToUpperInvariant();

    private static bool Covers(CommissionZone zone, string? country, string? region)
    {
        if (zone.Country is not null && !string.Equals(zone.Country.ToUpperInvariant(), country, StringComparison.Ordinal))
        {
            return false;
        }

        var regions = (zone.Regions ?? []).Select(Normalise).ToList();
        return regions.Count == 0 || (region is not null && regions.Contains(region, StringComparer.Ordinal));
    }
}
