// <copyright file="SelfBillingParties.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The two parties of a self-billed document: the supplier, from its record and billing address, and the company that
/// issues the document on its behalf.
/// </summary>
/// <param name="store">The records.</param>
public sealed class SelfBillingParties(SelfBillingStore store)
{
    private const string DefaultCountry = "IT";
    private static readonly string[] Languages = ["it", "de", "fr", "en"];

    /// <summary>The company party.</summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The party.</returns>
    public static SelfBillingParty Company(Tenant tenant)
    {
        ArgumentNullException.ThrowIfNull(tenant);
        var profile = SdiTenantProfile.From(tenant);
        return new SelfBillingParty(
            Clean(tenant.LegalName) ?? tenant.Name,
            FirstName: null,
            LastName: null,
            Clean(tenant.VatNumber),
            Clean(tenant.FiscalCode),
            Clean(tenant.UidNumber),
            profile.Street,
            profile.PostalCode,
            profile.City,
            profile.Province,
            Clean(tenant.Country)?.ToUpperInvariant() ?? DefaultCountry,
            Clean(tenant.Iban),
            Clean(tenant.QrIban),
            Email: null,
            Language: null,
            tenant.SdiCode,
            tenant.PecEmail);
    }

    /// <summary>
    /// The language of the documents: the one of the agreement, else of the supplier, else of the procedure (Italian for
    /// Italy, German for Switzerland).
    /// </summary>
    /// <param name="agreementLanguage">The language of the agreement.</param>
    /// <param name="supplier">The supplier.</param>
    /// <param name="regime">The procedure.</param>
    /// <returns>The two letter code.</returns>
    public static string DocumentLanguage(string? agreementLanguage, SelfBillingParty supplier, string regime)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return Language(agreementLanguage) ?? supplier.Language ?? (string.Equals(regime, "CH", StringComparison.Ordinal) ? "de" : "it");
    }

    /// <summary>The supplier party.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The party.</returns>
    public Task<SelfBillingParty> SupplierAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return SupplierCoreAsync(supplier, cancellationToken);
    }

    private static string? Language(string? value)
    {
        var text = value?.Trim().ToLowerInvariant();
        var code = text is { Length: >= 2 } ? text[..2] : null;
        return code is not null && Languages.Contains(code, StringComparer.Ordinal) ? code : null;
    }

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private async Task<SelfBillingParty> SupplierCoreAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var contactId = supplier.ContactId ?? supplier.Id;
        var contact = await store.Contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        var addresses = await store.Addresses.ListAsync(a => a.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        var address = addresses.FirstOrDefault(a => string.Equals(a.Type, ContactAddressTypes.Billing, StringComparison.Ordinal)) ?? (addresses.Count > 0 ? addresses[0] : null);
        var name = Clean(contact?.DisplayName) ?? supplier.CompanyName;
        var vat = Clean(supplier.VatNumber) ?? Clean(contact?.VatNumber);
        var uid = Clean(contact?.UidNumber) ?? (vat?.StartsWith("CHE", StringComparison.OrdinalIgnoreCase) == true ? vat : null);
        var isPerson = Clean(contact?.CompanyName) is null;
        var street = address is null ? null : Clean($"{address.Street} {address.HouseNumber}");
        return new SelfBillingParty(
            name,
            isPerson ? Clean(contact?.FirstName) : null,
            isPerson ? Clean(contact?.LastName) : null,
            vat,
            Clean(supplier.FiscalCode) ?? Clean(contact?.FiscalCode),
            uid,
            street,
            Clean(address?.PostalCode),
            Clean(address?.City),
            Clean(address?.StateCanton),
            Clean(contact?.Country)?.ToUpperInvariant() ?? DefaultCountry,
            Clean(contact?.Iban),
            Clean(contact?.QrIban),
            contact?.Email,
            Language(contact?.DocumentLanguage),
            SdiCode: null,
            Pec: null);
    }
}
