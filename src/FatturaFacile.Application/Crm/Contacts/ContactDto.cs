// <copyright file="ContactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// A contact as exposed by the API (Laravel "ContactResource"). The addresses and persons are present only when the
/// endpoint loads them.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The owning tenant.</param>
/// <param name="Type">The relationship type.</param>
/// <param name="LegalType">The legal type.</param>
/// <param name="Country">The country code.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="Phone">The phone number.</param>
/// <param name="VatNumber">The VAT number.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="UidNumber">The UID number.</param>
/// <param name="EoriNumber">The EORI number.</param>
/// <param name="DefaultIncoterm">The default incoterm.</param>
/// <param name="SdiCode">The SDI recipient code.</param>
/// <param name="Pec">The certified e-mail address.</param>
/// <param name="IsPublicAdministration">Whether the contact is a public administration.</param>
/// <param name="IsHealthcareEntity">Whether the contact is a healthcare entity.</param>
/// <param name="IpaOfficeName">The IPA office name.</param>
/// <param name="IpaAdministrationName">The IPA administration name.</param>
/// <param name="IpaStatus">The IPA status.</param>
/// <param name="IpaVerifiedAt">When the IPA data was verified.</param>
/// <param name="NsoEndpointId">The NSO endpoint identifier.</param>
/// <param name="DocumentLanguage">The document language.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="QrIban">The QR-IBAN.</param>
/// <param name="PaymentTermsDays">The days to pay.</param>
/// <param name="PriceListId">The assigned price list.</param>
/// <param name="PaymentTermId">The assigned payment term.</param>
/// <param name="ParentId">The parent contact.</param>
/// <param name="HierarchyType">The kind of link to the parent.</param>
/// <param name="EbillRecipientId">The e-bill recipient identifier.</param>
/// <param name="EbillStatus">The e-bill status.</param>
/// <param name="EbillChannelType">The e-bill channel type.</param>
/// <param name="EbillVerifiedAt">When the e-bill channel was verified.</param>
/// <param name="EbillOptInPreferred">Whether e-billing is preferred.</param>
/// <param name="FiscalVerifiedAt">When the fiscal identifiers were verified.</param>
/// <param name="FiscalVerificationSource">The fiscal verification source.</param>
/// <param name="RegistrySource">The registry source.</param>
/// <param name="ReaNumberProvince">The REA number and province.</param>
/// <param name="ShareCapital">The share capital.</param>
/// <param name="LegalForm">The legal form.</param>
/// <param name="VatActiveStatus">The VAT activity status.</param>
/// <param name="RegistryLastVerifiedAt">When the registry data was verified.</param>
/// <param name="CreatedAt">When the contact was created.</param>
/// <param name="UpdatedAt">When the contact was last updated.</param>
/// <param name="Addresses">The addresses, when loaded.</param>
/// <param name="Persons">The persons, when loaded.</param>
public sealed record ContactDto(
    Guid Id,
    Guid? TenantId,
    string Type,
    string? LegalType,
    string Country,
    string? CompanyName,
    string? FirstName,
    string? LastName,
    string? Email,
    string? Phone,
    string? VatNumber,
    string? FiscalCode,
    string? UidNumber,
    string? EoriNumber,
    string? DefaultIncoterm,
    string? SdiCode,
    string? Pec,
    bool IsPublicAdministration,
    bool IsHealthcareEntity,
    string? IpaOfficeName,
    string? IpaAdministrationName,
    string? IpaStatus,
    DateTime? IpaVerifiedAt,
    string? NsoEndpointId,
    string? DocumentLanguage,
    string? Iban,
    string? QrIban,
    int PaymentTermsDays,
    Guid? PriceListId,
    Guid? PaymentTermId,
    Guid? ParentId,
    string? HierarchyType,
    string? EbillRecipientId,
    string EbillStatus,
    string? EbillChannelType,
    DateTime? EbillVerifiedAt,
    bool EbillOptInPreferred,
    DateTime? FiscalVerifiedAt,
    string? FiscalVerificationSource,
    string? RegistrySource,
    string? ReaNumberProvince,
    [property: FixedScaleDecimal(2)] decimal? ShareCapital,
    string? LegalForm,
    string? VatActiveStatus,
    DateTime? RegistryLastVerifiedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ContactAddressDto>? Addresses = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<ContactPersonDto>? Persons = null);
