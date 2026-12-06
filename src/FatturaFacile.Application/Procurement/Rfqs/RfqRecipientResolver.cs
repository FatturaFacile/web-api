// <copyright file="RfqRecipientResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Resolves the address and the language of a supplier (Laravel "RfqSupplierRecipientResolver"): the contact e-mail; the
/// language from the supplier metadata ("locale" or "language"), else from the country of the contact or the tenant.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="tenantRecords">The tenant repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class RfqRecipientResolver(IRepository<Contact> contacts, IRepository<Tenant> tenantRecords, ITenantProvider tenants)
{
    private static readonly string[] SupportedLocales = ["it", "en", "de", "fr"];

    /// <summary>
    /// Resolves the recipient of a supplier.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recipient.</returns>
    public Task<RfqRecipient> ResolveAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        return ResolveCoreAsync(supplier, cancellationToken);
    }

    private static string? MetadataLocale(Supplier supplier)
    {
        try
        {
            using var document = JsonDocument.Parse(supplier.Metadata);
            return document.RootElement.ValueKind == JsonValueKind.Object
                ? new[] { "locale", "language" }.Select(name => SupportedLocaleOf(document.RootElement, name)).FirstOrDefault(locale => locale is not null)
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string? SupportedLocaleOf(JsonElement metadata, string name)
    {
        var locale = metadata.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString()?.ToLowerInvariant() : null;
        return locale is not null && SupportedLocales.Contains(locale, StringComparer.Ordinal) ? locale : null;
    }

    private static string LocaleOf(string country) =>
        country.ToUpperInvariant() switch
        {
            "DE" or "AT" or "CH" => "de",
            "FR" or "BE" or "LU" => "fr",
            "IT" or "SM" or "VA" => "it",
            _ => "en",
        };

    private async Task<RfqRecipient> ResolveCoreAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(supplier.ContactId ?? supplier.Id, cancellationToken).ConfigureAwait(false);
        var email = string.IsNullOrWhiteSpace(contact?.Email) ? null : contact.Email.Trim();
        if (MetadataLocale(supplier) is { } metadata)
        {
            return new RfqRecipient(email, metadata, supplier.CompanyName);
        }

        var country = contact?.Country ?? await TenantCountryAsync(cancellationToken).ConfigureAwait(false);
        return new RfqRecipient(email, LocaleOf(country), supplier.CompanyName);
    }

    private async Task<string> TenantCountryAsync(CancellationToken cancellationToken)
    {
        var tenant = tenants.TenantId is { } id ? await tenantRecords.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return tenant?.Country ?? "IT";
    }
}
