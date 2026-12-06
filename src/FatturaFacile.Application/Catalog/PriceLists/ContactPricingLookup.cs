// <copyright file="ContactPricingLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// <see cref="IContactPricingLookup"/> backed by the contacts of the active tenant.
/// </summary>
/// <param name="contacts">The contact repository.</param>
public sealed class ContactPricingLookup(IRepository<Contact> contacts) : IContactPricingLookup
{
    /// <inheritdoc/>
    public Task<bool> ExistsAsync(Guid contactId, CancellationToken cancellationToken) =>
        contacts.AnyAsync(c => c.Id == contactId, cancellationToken);

    /// <inheritdoc/>
    public async Task<Guid?> GetPriceListIdAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        return contact?.PriceListId;
    }
}
