// <copyright file="SaveContactCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Creates a contact ("POST /api/v1/crm/contacts") or updates the supplied fields of one ("PUT|PATCH
/// /api/v1/crm/contacts/{id}"). An absent field is left unchanged, a present null clears it.
/// </summary>
/// <param name="Id">The contact to update, or <see langword="null"/> to create one.</param>
public sealed record SaveContactCommand(Guid? Id = null) : ICommand<ContactDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the relationship type.
    /// </summary>
    public Optional<string?> Type { get; init; }

    /// <summary>
    /// Gets the country code.
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the legal type.
    /// </summary>
    public Optional<string?> LegalType { get; init; }

    /// <summary>
    /// Gets the company name.
    /// </summary>
    public Optional<string?> CompanyName { get; init; }

    /// <summary>
    /// Gets the first name.
    /// </summary>
    public Optional<string?> FirstName { get; init; }

    /// <summary>
    /// Gets the last name.
    /// </summary>
    public Optional<string?> LastName { get; init; }

    /// <summary>
    /// Gets the e-mail address.
    /// </summary>
    public Optional<string?> Email { get; init; }

    /// <summary>
    /// Gets the phone number.
    /// </summary>
    public Optional<string?> Phone { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public Optional<string?> VatNumber { get; init; }

    /// <summary>
    /// Gets the fiscal code.
    /// </summary>
    public Optional<string?> FiscalCode { get; init; }

    /// <summary>
    /// Gets the UID number.
    /// </summary>
    public Optional<string?> UidNumber { get; init; }

    /// <summary>
    /// Gets the EORI number.
    /// </summary>
    public Optional<string?> EoriNumber { get; init; }

    /// <summary>
    /// Gets the SDI recipient code.
    /// </summary>
    public Optional<string?> SdiCode { get; init; }

    /// <summary>
    /// Gets the certified e-mail address.
    /// </summary>
    public Optional<string?> Pec { get; init; }

    /// <summary>
    /// Gets the default incoterm.
    /// </summary>
    public Optional<string?> DefaultIncoterm { get; init; }

    /// <summary>
    /// Gets the public administration flag.
    /// </summary>
    public Optional<bool?> IsPublicAdministration { get; init; }

    /// <summary>
    /// Gets the healthcare entity flag.
    /// </summary>
    public Optional<bool?> IsHealthcareEntity { get; init; }

    /// <summary>
    /// Gets the e-billing preference.
    /// </summary>
    public Optional<bool?> EbillOptInPreferred { get; init; }

    /// <summary>
    /// Gets the document language.
    /// </summary>
    public Optional<string?> DocumentLanguage { get; init; }

    /// <summary>
    /// Gets the IBAN.
    /// </summary>
    public Optional<string?> Iban { get; init; }

    /// <summary>
    /// Gets the QR-IBAN.
    /// </summary>
    public Optional<string?> QrIban { get; init; }

    /// <summary>
    /// Gets the registry source.
    /// </summary>
    public Optional<string?> RegistrySource { get; init; }

    /// <summary>
    /// Gets the REA number and province.
    /// </summary>
    public Optional<string?> ReaNumberProvince { get; init; }

    /// <summary>
    /// Gets the share capital.
    /// </summary>
    public Optional<decimal?> ShareCapital { get; init; }

    /// <summary>
    /// Gets the legal form.
    /// </summary>
    public Optional<string?> LegalForm { get; init; }

    /// <summary>
    /// Gets the VAT activity status.
    /// </summary>
    public Optional<string?> VatActiveStatus { get; init; }

    /// <summary>
    /// Gets when the registry data was last verified.
    /// </summary>
    public Optional<DateTime?> RegistryLastVerifiedAt { get; init; }

    /// <summary>
    /// Gets the days to pay.
    /// </summary>
    public Optional<int?> PaymentTermsDays { get; init; }

    /// <summary>
    /// Gets the assigned price list.
    /// </summary>
    public Optional<Guid?> PriceListId { get; init; }

    /// <summary>
    /// Gets the assigned payment term.
    /// </summary>
    public Optional<Guid?> PaymentTermId { get; init; }

    /// <summary>
    /// Gets the parent contact.
    /// </summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>
    /// Gets the kind of link to the parent contact.
    /// </summary>
    public Optional<string?> HierarchyType { get; init; }

    /// <summary>
    /// Gets the default billing address to create or update.
    /// </summary>
    public Optional<ContactAddressInput?> Address { get; init; }
}
