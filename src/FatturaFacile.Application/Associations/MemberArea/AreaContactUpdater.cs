// <copyright file="AreaContactUpdater.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Shared persistence helper for updating contact data from the member area.
/// </summary>
public static class AreaContactUpdater
{
    /// <summary>
    /// Updates contact fields and billing address and persists changes.
    /// </summary>
    /// <param name="contact">The tracked contact.</param>
    /// <param name="patch">The contact patch values.</param>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="addresses">The contact address repository.</param>
    /// <param name="unitOfWork">The unit of work.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated contact summary.</returns>
    public static Task<UpdateAreaContactResultDto> UpdateAsync(
        Contact contact,
        AreaContactPatch patch,
        IRepository<Contact> contacts,
        IRepository<ContactAddress> addresses,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(patch);
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(addresses);
        ArgumentNullException.ThrowIfNull(unitOfWork);

        return UpdateCoreAsync(contact, patch, contacts, addresses, unitOfWork, cancellationToken);
    }

    private static async Task<UpdateAreaContactResultDto> UpdateCoreAsync(
        Contact contact,
        AreaContactPatch patch,
        IRepository<Contact> contacts,
        IRepository<ContactAddress> addresses,
        IUnitOfWork unitOfWork,
        CancellationToken cancellationToken)
    {
        var tracked = await contacts.GetByIdAsync(contact.Id, cancellationToken).ConfigureAwait(false)
            ?? contact;

        if (patch.HasEmail || patch.HasPhone)
        {
            tracked.SetChannels(
                patch.HasEmail ? patch.Email : tracked.Email,
                patch.HasPhone ? patch.Phone : tracked.Phone);
        }

        if (patch.Address is { } address)
        {
            var existing = await addresses.ListAsync(
                a => a.ContactId == tracked.Id && a.Type == ContactAddressTypes.Billing,
                cancellationToken).ConfigureAwait(false);
            var trackedAddress = existing.Count > 0
                ? await addresses.GetByIdAsync(existing[0].Id, cancellationToken).ConfigureAwait(false)
                : null;

            if (trackedAddress is null)
            {
                var created = new ContactAddress(
                    tracked.Id,
                    address.Street!,
                    address.PostalCode!,
                    address.City!,
                    tracked.Country);
                created.SetLocation(
                    address.Street!,
                    address.HouseNumber,
                    address.PostalCode!,
                    address.City!,
                    address.StateCanton,
                    tracked.Country);
                created.AssignTenant(tracked.TenantId);
                await addresses.AddAsync(created, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                trackedAddress.SetLocation(
                    address.Street!,
                    address.HouseNumber,
                    address.PostalCode!,
                    address.City!,
                    address.StateCanton,
                    tracked.Country);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new UpdateAreaContactResultDto(tracked.Email, tracked.Phone);
    }
}
