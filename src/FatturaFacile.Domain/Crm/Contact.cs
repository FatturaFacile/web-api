// <copyright file="Contact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>
/// A customer, supplier or lead of a tenant (table "contacts"). The API-managed attributes (identity, channels,
/// fiscal identifiers, banking, registry data and links) have intention-revealing mutators; the e-billing, IPA and
/// fiscal verification state is owned by the verification flows.
/// </summary>
/// <param name="type">The relationship type (see <see cref="ContactTypes"/>).</param>
/// <param name="country">The ISO 3166-1 alpha-2 country code, upper case.</param>
public sealed partial class Contact(string type, string country) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the company name.
    /// </summary>
    public const int CompanyNameMaxLength = 255;

    /// <summary>
    /// The maximum length of a first or last name.
    /// </summary>
    public const int PersonNameMaxLength = 100;

    /// <summary>
    /// The maximum length of the phone number.
    /// </summary>
    public const int PhoneMaxLength = 50;

    /// <summary>
    /// The maximum length of the e-mail address.
    /// </summary>
    public const int EmailMaxLength = 255;

    /// <summary>
    /// The maximum length of an IBAN.
    /// </summary>
    public const int IbanMaxLength = 34;

    /// <summary>
    /// The maximum length of a VAT, UID, EORI or fiscal code.
    /// </summary>
    public const int IdentifierMaxLength = 30;

    /// <summary>
    /// The maximum length of the REA number and province.
    /// </summary>
    public const int ReaMaxLength = 40;

    /// <summary>
    /// The maximum length of the SDI recipient code.
    /// </summary>
    public const int SdiCodeMaxLength = 7;

    /// <summary>
    /// The maximum length of the default incoterm.
    /// </summary>
    public const int IncotermMaxLength = 10;

    /// <summary>
    /// The maximum length of the hierarchy type.
    /// </summary>
    public const int HierarchyTypeMaxLength = 50;

    /// <summary>
    /// The default number of days a customer has to pay.
    /// </summary>
    public const int DefaultPaymentTermsDays = 30;

    /// <summary>
    /// The code of a contact made its own parent.
    /// </summary>
    public const string SelfParentCode = "contact_self_parent";

    /// <summary>
    /// The e-billing status of a contact that was never verified.
    /// </summary>
    public const string UnknownEbillStatus = "unknown";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the relationship type (see <see cref="ContactTypes"/>).
    /// </summary>
    public string Type { get; private set; } = RequireType(type);

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country code.
    /// </summary>
    public string Country { get; private set; } = RequireCountry(country);

    /// <summary>
    /// Gets the legal type (see <see cref="LegalTypes"/>), when known.
    /// </summary>
    public string? LegalType { get; private set; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public string? CompanyName { get; private set; }

    /// <summary>
    /// Gets the first name of a natural person.
    /// </summary>
    public string? FirstName { get; private set; }

    /// <summary>
    /// Gets the last name of a natural person.
    /// </summary>
    public string? LastName { get; private set; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public string? Email { get; private set; }

    /// <summary>
    /// Gets the phone number.
    /// </summary>
    public string? Phone { get; private set; }

    /// <summary>
    /// Gets the VAT number (normalized: no spaces, dots or dashes, upper case).
    /// </summary>
    public string? VatNumber { get; private set; }

    /// <summary>
    /// Gets the Italian fiscal code (normalized).
    /// </summary>
    public string? FiscalCode { get; private set; }

    /// <summary>
    /// Gets the Swiss UID number (normalized).
    /// </summary>
    public string? UidNumber { get; private set; }

    /// <summary>
    /// Gets the EORI number (normalized).
    /// </summary>
    public string? EoriNumber { get; private set; }

    /// <summary>
    /// Gets the default incoterm of the documents of the contact.
    /// </summary>
    public string? DefaultIncoterm { get; private set; }

    /// <summary>
    /// Gets the SDI recipient code.
    /// </summary>
    public string? SdiCode { get; private set; }

    /// <summary>
    /// Gets the certified e-mail address (PEC).
    /// </summary>
    public string? Pec { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the contact is a public administration.
    /// </summary>
    public bool IsPublicAdministration { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the contact is a healthcare entity.
    /// </summary>
    public bool IsHealthcareEntity { get; private set; }

    /// <summary>
    /// Gets the IPA office name.
    /// </summary>
    public string? IpaOfficeName { get; }

    /// <summary>
    /// Gets the IPA administration name.
    /// </summary>
    public string? IpaAdministrationName { get; }

    /// <summary>
    /// Gets the IPA verification status.
    /// </summary>
    public string? IpaStatus { get; }

    /// <summary>
    /// Gets when the IPA data was verified.
    /// </summary>
    public DateTime? IpaVerifiedAt { get; }

    /// <summary>
    /// Gets the NSO endpoint identifier.
    /// </summary>
    public string? NsoEndpointId { get; }

    /// <summary>
    /// Gets the language of the documents addressed to the contact.
    /// </summary>
    public string? DocumentLanguage { get; private set; }

    /// <summary>
    /// Gets the IBAN.
    /// </summary>
    public string? Iban { get; private set; }

    /// <summary>
    /// Gets the QR-IBAN.
    /// </summary>
    public string? QrIban { get; private set; }

    /// <summary>
    /// Gets the days a customer has to pay (default 30).
    /// </summary>
    public int PaymentTermsDays { get; private set; } = DefaultPaymentTermsDays;

    /// <summary>
    /// Gets the price list assigned to the contact, when any.
    /// </summary>
    public Guid? PriceListId { get; private set; }

    /// <summary>
    /// Gets the payment term assigned to the contact, when any.
    /// </summary>
    public Guid? PaymentTermId { get; private set; }

    /// <summary>
    /// Gets the parent contact (group hierarchy), when any.
    /// </summary>
    public Guid? ParentId { get; private set; }

    /// <summary>
    /// Gets the kind of link to the parent contact.
    /// </summary>
    public string? HierarchyType { get; private set; }

    /// <summary>
    /// Gets the e-bill recipient identifier.
    /// </summary>
    public string? EbillRecipientId { get; private set; }

    /// <summary>
    /// Gets the e-bill status ("unknown" until verified).
    /// </summary>
    public string EbillStatus { get; private set; } = UnknownEbillStatus;

    /// <summary>
    /// Gets the e-bill channel type.
    /// </summary>
    public string? EbillChannelType { get; private set; }

    /// <summary>
    /// Gets the moment the contact accepted the customer portal privacy notice, when recorded.
    /// </summary>
    public DateTime? PortalConsentAt { get; private set; }

    /// <summary>
    /// Gets when the e-bill channel was verified.
    /// </summary>
    public DateTime? EbillVerifiedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether e-billing is preferred when available.
    /// </summary>
    public bool EbillOptInPreferred { get; private set; } = true;

    /// <summary>
    /// Gets when the fiscal identifiers were last verified.
    /// </summary>
    public DateTime? FiscalVerifiedAt { get; private set; }

    /// <summary>
    /// Gets the source of the last fiscal verification.
    /// </summary>
    public string? FiscalVerificationSource { get; private set; }

    /// <summary>
    /// Gets the business registry the company data comes from (see <see cref="ContactRegistryValues.Sources"/>).
    /// </summary>
    public string? RegistrySource { get; private set; }

    /// <summary>
    /// Gets the REA number and province.
    /// </summary>
    public string? ReaNumberProvince { get; private set; }

    /// <summary>
    /// Gets the share capital.
    /// </summary>
    public decimal? ShareCapital { get; private set; }

    /// <summary>
    /// Gets the legal form (see <see cref="ContactRegistryValues.LegalForms"/>).
    /// </summary>
    public string? LegalForm { get; private set; }

    /// <summary>
    /// Gets the VAT activity status (see <see cref="ContactRegistryValues.VatActiveStatuses"/>).
    /// </summary>
    public string? VatActiveStatus { get; private set; }

    /// <summary>
    /// Gets when the registry data was last verified.
    /// </summary>
    public DateTime? RegistryLastVerifiedAt { get; private set; }

    /// <summary>
    /// Gets the display name: the company name, else the full name of the person.
    /// </summary>
    public string DisplayName => !string.IsNullOrWhiteSpace(CompanyName)
        ? CompanyName
        : string.Join(' ', new[] { FirstName, LastName }.Where(part => !string.IsNullOrWhiteSpace(part)));

    [GeneratedRegex(@"[\s.\-]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IdentifierNoise { get; }

    [GeneratedRegex("^[A-Z]{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CountryPattern { get; }

    /// <summary>
    /// Normalizes a fiscal identifier: no whitespace, dots or dashes, upper case; blank becomes <see langword="null"/>.
    /// </summary>
    /// <param name="value">The raw identifier.</param>
    /// <returns>The normalized identifier, or <see langword="null"/>.</returns>
    public static string? NormalizeIdentifier(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : IdentifierNoise.Replace(value, string.Empty).ToUpperInvariant();

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the relationship type.
    /// </summary>
    /// <param name="type">The new type.</param>
    /// <exception cref="ArgumentOutOfRangeException">The type is not supported.</exception>
    public void ChangeType(string type) => Type = RequireType(type);

    /// <summary>
    /// Changes the country.
    /// </summary>
    /// <param name="country">The ISO 3166-1 alpha-2 code, upper case.</param>
    /// <exception cref="ArgumentOutOfRangeException">The country is not two upper case letters.</exception>
    public void ChangeCountry(string country) => Country = RequireCountry(country);

    /// <summary>
    /// Sets the legal profile.
    /// </summary>
    /// <param name="legalType">The legal type, or <see langword="null"/>.</param>
    /// <param name="companyName">The company name, or <see langword="null"/>.</param>
    /// <param name="firstName">The first name, or <see langword="null"/>.</param>
    /// <param name="lastName">The last name, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The legal type is not supported or a text is too long.</exception>
    public void SetLegalProfile(string? legalType, string? companyName, string? firstName, string? lastName)
    {
        if (legalType is not null && !LegalTypes.IsValid(legalType))
        {
            throw new ArgumentOutOfRangeException(nameof(legalType), legalType, "Unknown legal type.");
        }

        LegalType = legalType;
        CompanyName = CatalogText.Optional(companyName, CompanyNameMaxLength, nameof(companyName));
        FirstName = CatalogText.Optional(firstName, PersonNameMaxLength, nameof(firstName));
        LastName = CatalogText.Optional(lastName, PersonNameMaxLength, nameof(lastName));
    }

    /// <summary>
    /// Sets the e-mail address and the phone number.
    /// </summary>
    /// <param name="email">The e-mail address, or <see langword="null"/>.</param>
    /// <param name="phone">The phone number, or <see langword="null"/>.</param>
    public void SetChannels(string? email, string? phone)
    {
        Email = CatalogText.Optional(email, EmailMaxLength, nameof(email));
        Phone = CatalogText.Optional(phone, PhoneMaxLength, nameof(phone));
    }

    /// <summary>
    /// Sets the fiscal identifiers; each value is normalized (no spaces, dots or dashes, upper case).
    /// </summary>
    /// <param name="vatNumber">The VAT number, or <see langword="null"/>.</param>
    /// <param name="fiscalCode">The fiscal code, or <see langword="null"/>.</param>
    /// <param name="uidNumber">The UID number, or <see langword="null"/>.</param>
    /// <param name="eoriNumber">The EORI number, or <see langword="null"/>.</param>
    public void SetFiscalIdentifiers(string? vatNumber, string? fiscalCode, string? uidNumber, string? eoriNumber)
    {
        VatNumber = NormalizeIdentifier(vatNumber, nameof(vatNumber));
        FiscalCode = NormalizeIdentifier(fiscalCode, nameof(fiscalCode));
        UidNumber = NormalizeIdentifier(uidNumber, nameof(uidNumber));
        EoriNumber = NormalizeIdentifier(eoriNumber, nameof(eoriNumber));
    }

    /// <summary>
    /// Sets the electronic invoicing coordinates.
    /// </summary>
    /// <param name="sdiCode">The SDI recipient code, or <see langword="null"/>.</param>
    /// <param name="pec">The certified e-mail address, or <see langword="null"/>.</param>
    /// <param name="defaultIncoterm">The default incoterm, or <see langword="null"/>.</param>
    public void SetInvoicing(string? sdiCode, string? pec, string? defaultIncoterm)
    {
        SdiCode = CatalogText.Optional(sdiCode, SdiCodeMaxLength, nameof(sdiCode));
        Pec = CatalogText.Optional(pec, EmailMaxLength, nameof(pec));
        DefaultIncoterm = CatalogText.Optional(defaultIncoterm, IncotermMaxLength, nameof(defaultIncoterm));
    }

    /// <summary>
    /// Sets the public sector flags.
    /// </summary>
    /// <param name="isPublicAdministration">Whether the contact is a public administration.</param>
    /// <param name="isHealthcareEntity">Whether the contact is a healthcare entity.</param>
    public void SetPublicSector(bool isPublicAdministration, bool isHealthcareEntity)
    {
        IsPublicAdministration = isPublicAdministration;
        IsHealthcareEntity = isHealthcareEntity;
    }

    /// <summary>
    /// Sets the bank coordinates.
    /// </summary>
    /// <param name="iban">The IBAN, or <see langword="null"/>.</param>
    /// <param name="qrIban">The QR-IBAN, or <see langword="null"/>.</param>
    public void SetBanking(string? iban, string? qrIban)
    {
        Iban = CatalogText.Optional(iban, IbanMaxLength, nameof(iban));
        QrIban = CatalogText.Optional(qrIban, IbanMaxLength, nameof(qrIban));
    }

    /// <summary>
    /// Sets the days a customer has to pay; a missing value restores 30.
    /// </summary>
    /// <param name="days">The days (zero or more), or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The days are negative.</exception>
    public void SetPaymentTermsDays(int? days)
    {
        var value = days ?? DefaultPaymentTermsDays;
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(days), days, "The days cannot be negative.");
        }

        PaymentTermsDays = value;
    }

    /// <summary>
    /// Sets the language of the documents addressed to the contact.
    /// </summary>
    /// <param name="language">The language, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The language is not supported.</exception>
    public void SetDocumentLanguage(string? language)
    {
        if (language is not null && !ContactRegistryValues.Contains(ContactRegistryValues.DocumentLanguages, language))
        {
            throw new ArgumentOutOfRangeException(nameof(language), language, "Unknown document language.");
        }

        DocumentLanguage = language;
    }

    /// <summary>
    /// Assigns the price list and the payment term of the contact.
    /// </summary>
    /// <param name="priceListId">The price list, or <see langword="null"/>.</param>
    /// <param name="paymentTermId">The payment term, or <see langword="null"/>.</param>
    public void SetCommercialTerms(Guid? priceListId, Guid? paymentTermId)
    {
        PriceListId = priceListId;
        PaymentTermId = paymentTermId;
    }

    /// <summary>
    /// Links the contact to a parent contact.
    /// </summary>
    /// <param name="parentId">The parent, or <see langword="null"/>.</param>
    /// <param name="hierarchyType">The kind of link, or <see langword="null"/>.</param>
    /// <exception cref="BusinessRuleViolationException">The contact would become its own parent.</exception>
    public void SetParent(Guid? parentId, string? hierarchyType)
    {
        if (parentId == Id)
        {
            throw new BusinessRuleViolationException(SelfParentCode, "A contact cannot be its own parent.");
        }

        ParentId = parentId;
        HierarchyType = CatalogText.Optional(hierarchyType, HierarchyTypeMaxLength, nameof(hierarchyType));
    }

    /// <summary>
    /// Sets the company registry data.
    /// </summary>
    /// <param name="source">The registry source, or <see langword="null"/>.</param>
    /// <param name="reaNumberProvince">The REA number and province, or <see langword="null"/>.</param>
    /// <param name="shareCapital">The share capital (zero or more), or <see langword="null"/>.</param>
    /// <param name="legalForm">The legal form, or <see langword="null"/>.</param>
    /// <param name="vatActiveStatus">The VAT activity status, or <see langword="null"/>.</param>
    /// <param name="lastVerifiedAt">When the data was last verified, or <see langword="null"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">A closed-list value is not supported or the capital is negative.</exception>
    public void SetRegistry(string? source, string? reaNumberProvince, decimal? shareCapital, string? legalForm, string? vatActiveStatus, DateTime? lastVerifiedAt)
    {
        RequireListed(ContactRegistryValues.Sources, source, nameof(source));
        RequireListed(ContactRegistryValues.LegalForms, legalForm, nameof(legalForm));
        RequireListed(ContactRegistryValues.VatActiveStatuses, vatActiveStatus, nameof(vatActiveStatus));
        if (shareCapital is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(shareCapital), shareCapital, "The share capital cannot be negative.");
        }

        RegistrySource = source;
        ReaNumberProvince = CatalogText.Optional(reaNumberProvince, ReaMaxLength, nameof(reaNumberProvince));
        ShareCapital = shareCapital;
        LegalForm = legalForm;
        VatActiveStatus = vatActiveStatus;
        RegistryLastVerifiedAt = lastVerifiedAt;
    }

    /// <summary>
    /// Sets whether e-billing is preferred when available.
    /// </summary>
    /// <param name="optIn">The preference.</param>
    public void SetEbillOptIn(bool optIn) => EbillOptInPreferred = optIn;

    /// <summary>
    /// Stores what the eBill participant directory answered about the contact.
    /// </summary>
    /// <param name="recipientId">The participant id, <see langword="null"/> when not enrolled.</param>
    /// <param name="status">The enrollment status.</param>
    /// <param name="channelType">The channel.</param>
    /// <param name="verifiedAt">When the directory was asked.</param>
    public void RecordEbillDirectory(string? recipientId, string status, string? channelType, DateTime verifiedAt)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        EbillRecipientId = recipientId;
        EbillStatus = status;
        EbillChannelType = channelType;
        EbillVerifiedAt = verifiedAt;
    }

    /// <summary>
    /// Records a successful fiscal verification.
    /// </summary>
    /// <param name="at">When the verification happened.</param>
    /// <param name="source">The verification source.</param>
    public void MarkFiscalVerified(DateTime at, string source)
    {
        FiscalVerifiedAt = at;
        FiscalVerificationSource = CatalogText.Required(source, ReaMaxLength, nameof(source));
    }

    /// <summary>
    /// Records that the contact accepted the customer portal privacy notice.
    /// </summary>
    /// <param name="at">When the consent was recorded.</param>
    public void RecordPortalConsent(DateTime at) => PortalConsentAt ??= at;

    private static string RequireType(string type) =>
        ContactTypes.IsValid(type) ? type : throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown contact type.");

    private static string RequireCountry(string country) =>
        country is not null && CountryPattern.IsMatch(country)
            ? country
            : throw new ArgumentOutOfRangeException(nameof(country), country, "The country must be two upper case letters.");

    private static void RequireListed(IReadOnlyList<string> allowed, string? value, string parameterName)
    {
        if (value is not null && !ContactRegistryValues.Contains(allowed, value))
        {
            throw new ArgumentOutOfRangeException(parameterName, value, "The value is not supported.");
        }
    }

    private static string? NormalizeIdentifier(string? value, string parameterName)
    {
        var normalized = NormalizeIdentifier(value);
        return normalized is null ? null : CatalogText.Required(normalized, IdentifierMaxLength, parameterName);
    }
}
