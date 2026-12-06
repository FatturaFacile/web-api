// <copyright file="ContactAddress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// A postal address of a <see cref="Contact"/> (table "contact_addresses"); at most one address per contact and type
/// is the default one.
/// </summary>
/// <param name="contactId">The owning contact.</param>
/// <param name="street">The street.</param>
/// <param name="postalCode">The postal code.</param>
/// <param name="city">The city.</param>
/// <param name="country">The ISO 3166-1 alpha-2 country code, upper case.</param>
public sealed partial class ContactAddress(Guid contactId, string street, string postalCode, string city, string country) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the street, city and recipient name.
    /// </summary>
    public const int TextMaxLength = 255;

    /// <summary>
    /// The maximum length of the label.
    /// </summary>
    public const int LabelMaxLength = 100;

    /// <summary>
    /// The maximum length of the house number and postal code.
    /// </summary>
    public const int CodeMaxLength = 20;

    /// <summary>
    /// The maximum length of the state or canton.
    /// </summary>
    public const int StateMaxLength = 50;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the owning contact.
    /// </summary>
    public Guid ContactId { get; } = contactId;

    /// <summary>
    /// Gets the purpose (see <see cref="ContactAddressTypes"/>).
    /// </summary>
    public string Type { get; private set; } = ContactAddressTypes.Billing;

    /// <summary>
    /// Gets the label.
    /// </summary>
    public string? Label { get; private set; }

    /// <summary>
    /// Gets the name of the recipient.
    /// </summary>
    public string? RecipientName { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the default address of its type.
    /// </summary>
    public bool IsDefault { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets the street.
    /// </summary>
    public string Street { get; private set; } = CatalogText.Required(street, TextMaxLength, nameof(street));

    /// <summary>
    /// Gets the house number.
    /// </summary>
    public string? HouseNumber { get; private set; }

    /// <summary>
    /// Gets the postal code.
    /// </summary>
    public string PostalCode { get; private set; } = CatalogText.Required(postalCode, CodeMaxLength, nameof(postalCode));

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string City { get; private set; } = CatalogText.Required(city, TextMaxLength, nameof(city));

    /// <summary>
    /// Gets the state or canton.
    /// </summary>
    public string? StateCanton { get; private set; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country code.
    /// </summary>
    public string Country { get; private set; } = RequireCountry(country);

    [GeneratedRegex("^[A-Z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the postal location.
    /// </summary>
    /// <param name="street">The street.</param>
    /// <param name="houseNumber">The house number, or <see langword="null"/>.</param>
    /// <param name="postalCode">The postal code.</param>
    /// <param name="city">The city.</param>
    /// <param name="stateCanton">The state or canton, or <see langword="null"/>.</param>
    /// <param name="country">The ISO 3166-1 alpha-2 code, upper case.</param>
    public void SetLocation(string street, string? houseNumber, string postalCode, string city, string? stateCanton, string country)
    {
        Street = CatalogText.Required(street, TextMaxLength, nameof(street));
        HouseNumber = CatalogText.Optional(houseNumber, CodeMaxLength, nameof(houseNumber));
        PostalCode = CatalogText.Required(postalCode, CodeMaxLength, nameof(postalCode));
        City = CatalogText.Required(city, TextMaxLength, nameof(city));
        StateCanton = CatalogText.Optional(stateCanton, StateMaxLength, nameof(stateCanton));
        Country = RequireCountry(country);
    }

    /// <summary>
    /// Sets the purpose of the address; a missing value restores "billing".
    /// </summary>
    /// <param name="type">The type, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is not supported.</exception>
    public void SetType(string? type)
    {
        var value = type ?? ContactAddressTypes.Billing;
        Type = ContactAddressTypes.IsValid(value) ? value : throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown address type.");
    }

    /// <summary>
    /// Sets the descriptive attributes.
    /// </summary>
    /// <param name="label">The label, or <see langword="null"/>.</param>
    /// <param name="recipientName">The recipient name, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void SetDescription(string? label, string? recipientName, string? notes)
    {
        Label = CatalogText.Optional(label, LabelMaxLength, nameof(label));
        RecipientName = CatalogText.Optional(recipientName, TextMaxLength, nameof(recipientName));
        Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
    }

    /// <summary>
    /// Marks the address as the default one of its type, or not.
    /// </summary>
    /// <param name="isDefault">The new state.</param>
    public void SetDefault(bool isDefault) => IsDefault = isDefault;

    private static string RequireCountry(string country) =>
        country is not null && CountryPattern.IsMatch(country)
            ? country
            : throw new ArgumentOutOfRangeException(nameof(country), country, "The country must be two upper case letters.");
}
