// <copyright file="EcommerceCustomerResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Finds the customer of a shop order by e-mail, or creates a client contact with the billing address of the order.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="addresses">The addresses of the contacts.</param>
/// <param name="mappings">The mappings.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class EcommerceCustomerResolver(
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<EcommerceMapping> mappings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    private const string DefaultCountry = "IT";
    private const int CountryLength = 2;

    /// <summary>Finds or creates the contact of a customer and links it to the shop customer.</summary>
    /// <param name="channelId">The channel.</param>
    /// <param name="customer">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact.</returns>
    public Task<Contact> ResolveAsync(Guid channelId, RemoteCustomer customer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customer);
        return ResolveCoreAsync(channelId, customer, cancellationToken);
    }

    private static string? NullIfEmpty(string value) => value.Length > 0 ? value : null;

    private static string? CompanyName(RemoteCustomer customer, string email) =>
        customer.Company.Length > 0 ? customer.Company : AnonymousName(customer, email);

    private static string? AnonymousName(RemoteCustomer customer, string email) =>
        customer.FirstName.Length + customer.LastName.Length == 0 ? NullIfEmpty(email) : null;

    private async Task<Contact> ResolveCoreAsync(Guid channelId, RemoteCustomer customer, CancellationToken cancellationToken)
    {
        var email = customer.Email.Trim().ToLowerInvariant();
        var contact = email.Length > 0
            ? (await contacts.ListAsync(c => c.Email != null && c.Email.ToLower(CultureInfo.InvariantCulture) == email, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            : null;
        contact ??= await CreateAsync(customer, email, cancellationToken).ConfigureAwait(false);
        if (customer.RemoteId is { } remoteId)
        {
            await LinkAsync(channelId, remoteId, contact.Id, cancellationToken).ConfigureAwait(false);
        }

        return contact;
    }

    private async Task<Contact> CreateAsync(RemoteCustomer customer, string email, CancellationToken cancellationToken)
    {
        var address = customer.Address;
        var country = address.Country.Length == CountryLength && address.Country.All(char.IsAsciiLetterUpper)
            ? address.Country
            : await TenantCountryAsync(cancellationToken).ConfigureAwait(false);
        var contact = new Contact(ContactTypes.Client, country);
        contact.SetLegalProfile(legalType: null, CompanyName(customer, email), NullIfEmpty(customer.FirstName), NullIfEmpty(customer.LastName));
        contact.SetChannels(NullIfEmpty(email), NullIfEmpty(customer.Phone));
        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        if (address.Street.Length > 0 && address.PostalCode.Length > 0 && address.City.Length > 0)
        {
            var billing = new ContactAddress(contact.Id, address.Street, address.PostalCode, address.City, country);
            billing.SetLocation(address.Street, houseNumber: null, address.PostalCode, address.City, NullIfEmpty(address.State), country);
            billing.SetType(ContactAddressTypes.Billing);
            await addresses.AddAsync(billing, cancellationToken).ConfigureAwait(false);
        }

        return contact;
    }

    private async Task LinkAsync(Guid channelId, string remoteId, Guid contactId, CancellationToken cancellationToken)
    {
        var link = (await mappings.ListAsync(
            m => m.ChannelId == channelId && m.EntityType == EcommerceEntityTypes.Contact && m.RemoteId == remoteId,
            cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (link is null)
        {
            await mappings.AddAsync(new EcommerceMapping(channelId, EcommerceEntityTypes.Contact, contactId, remoteId), cancellationToken).ConfigureAwait(false);
            return;
        }

        link.LocalId = contactId;
        mappings.Update(link);
    }

    private async Task<string> TenantCountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return string.IsNullOrWhiteSpace(tenant?.Country) ? DefaultCountry : tenant.Country;
    }
}
