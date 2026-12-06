// <copyright file="IContactPricingLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Reads the pricing data of a contact (Laravel "Rule::exists('contacts', 'id')" and "contacts.price_list_id").
/// Contacts are not ported yet, so the default implementation accepts well-formed identifiers and knows no price list.
/// </summary>
public interface IContactPricingLookup
{
    /// <summary>
    /// Determines whether a contact exists for the active tenant.
    /// </summary>
    /// <param name="contactId">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the contact exists.</returns>
    public Task<bool> ExistsAsync(Guid contactId, CancellationToken cancellationToken);

    /// <summary>
    /// Gets the price list assigned to a contact.
    /// </summary>
    /// <param name="contactId">The contact identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price list, or <see langword="null"/> when none is assigned.</returns>
    public Task<Guid?> GetPriceListIdAsync(Guid contactId, CancellationToken cancellationToken);
}
