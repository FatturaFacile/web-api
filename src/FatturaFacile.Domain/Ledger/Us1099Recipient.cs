// <copyright file="Us1099Recipient.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A recipient of 1099 payments (table "us_1099_recipients", Laravel "Us1099Recipient"): the payee that receives the information
/// return, with the taxpayer identification number (kept protected, only its last four digits are readable), the address, the
/// default form and the W-9 receipt.
/// </summary>
public sealed class Us1099Recipient : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the name, the business name and the address line.
    /// </summary>
    public const int NameMaxLength = 190;

    /// <summary>
    /// The maximum length of the city.
    /// </summary>
    public const int CityMaxLength = 80;

    /// <summary>
    /// The maximum length of the ZIP code.
    /// </summary>
    public const int ZipMaxLength = 10;

    /// <summary>
    /// Initializes a new instance of the <see cref="Us1099Recipient"/> class.
    /// </summary>
    /// <param name="name">The name of the recipient.</param>
    /// <exception cref="ArgumentException">The name is blank or too long.</exception>
    public Us1099Recipient(string name)
    {
        Revise(name, businessName: null, Us1099Vocabulary.TinEin, Us1099Vocabulary.FormNec, isExempt: false, w9ReceivedOn: null);
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the contact (the supplier) the recipient is linked to, if any.
    /// </summary>
    public Guid? ContactId { get; private set; }

    /// <summary>
    /// Gets the name of the recipient.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the business name.
    /// </summary>
    public string? BusinessName { get; private set; }

    /// <summary>
    /// Gets the type of the taxpayer identification number.
    /// </summary>
    public string TinType { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the taxpayer identification number as stored (protected by the application, never the clear text).
    /// </summary>
    public string? Tin { get; private set; }

    /// <summary>
    /// Gets the last four digits of the taxpayer identification number.
    /// </summary>
    public string? TinLast4 { get; private set; }

    /// <summary>
    /// Gets the address line.
    /// </summary>
    public string? AddressLine { get; private set; }

    /// <summary>
    /// Gets the city.
    /// </summary>
    public string? City { get; private set; }

    /// <summary>
    /// Gets the two letter state code, upper case.
    /// </summary>
    public string? State { get; private set; }

    /// <summary>
    /// Gets the ZIP code.
    /// </summary>
    public string? Zip { get; private set; }

    /// <summary>
    /// Gets the form the payments of the recipient are reported on by default.
    /// </summary>
    public string DefaultForm { get; private set; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the recipient is exempt from 1099 reporting.
    /// </summary>
    public bool IsExempt { get; private set; }

    /// <summary>
    /// Gets the day the W-9 form was received, if it was.
    /// </summary>
    public DateOnly? W9ReceivedOn { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Replaces the identity and the reporting attributes of the recipient.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="businessName">The business name, or <see langword="null"/>.</param>
    /// <param name="tinType">The type of the taxpayer identification number.</param>
    /// <param name="defaultForm">The default form.</param>
    /// <param name="isExempt">Whether the recipient is exempt.</param>
    /// <param name="w9ReceivedOn">The day the W-9 was received, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">A text is blank or too long, or the type or the form is unknown.</exception>
    public void Revise(string name, string? businessName, string tinType, string defaultForm, bool isExempt, DateOnly? w9ReceivedOn)
    {
        if (!Us1099Vocabulary.IsTinType(tinType))
        {
            throw new ArgumentException("The taxpayer identification number type is not supported.", nameof(tinType));
        }

        if (!Us1099Vocabulary.IsForm(defaultForm))
        {
            throw new ArgumentException("The form is not supported.", nameof(defaultForm));
        }

        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        BusinessName = CatalogText.Optional(businessName, NameMaxLength, nameof(businessName));
        TinType = tinType;
        DefaultForm = defaultForm;
        IsExempt = isExempt;
        W9ReceivedOn = w9ReceivedOn;
    }

    /// <summary>
    /// Replaces the address; the state is stored in upper case.
    /// </summary>
    /// <param name="addressLine">The address line, or <see langword="null"/>.</param>
    /// <param name="city">The city, or <see langword="null"/>.</param>
    /// <param name="state">The two letter state code, or <see langword="null"/>.</param>
    /// <param name="zip">The ZIP code, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentException">A text is too long or the state is not made of two letters.</exception>
    public void Relocate(string? addressLine, string? city, string? state, string? zip)
    {
        AddressLine = CatalogText.Optional(addressLine, NameMaxLength, nameof(addressLine));
        City = CatalogText.Optional(city, CityMaxLength, nameof(city));
        State = state is null ? null : UsTaxVocabulary.NormalizeState(state);
        Zip = CatalogText.Optional(zip, ZipMaxLength, nameof(zip));
    }

    /// <summary>
    /// Links the recipient to a contact.
    /// </summary>
    /// <param name="contactId">The contact, or <see langword="null"/>.</param>
    public void LinkContact(Guid? contactId) => ContactId = contactId;

    /// <summary>
    /// Stores the taxpayer identification number.
    /// </summary>
    /// <param name="tin">The number in clear text, or <see langword="null"/> to forget it.</param>
    /// <param name="protect">Protects the clear text before it is stored.</param>
    /// <exception cref="ArgumentException">The text is not a taxpayer identification number.</exception>
    public void SetTin(string? tin, Func<string, string> protect)
    {
        ArgumentNullException.ThrowIfNull(protect);
        if (tin is null)
        {
            Tin = null;
            TinLast4 = null;
            return;
        }

        TinLast4 = Us1099Vocabulary.TinLast4(tin);
        Tin = protect(tin);
    }
}
