// <copyright file="ContactPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Crm;

/// <summary>
/// The fields of a contact request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class ContactPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveContactCommand _template;

    private ContactPayload(JsonFieldReader reader, SaveContactCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ContactPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveContactCommand
        {
            Type = reader.ReadString(body, "type"),
            Country = reader.ReadString(body, "country"),
            LegalType = reader.ReadString(body, "legal_type"),
            CompanyName = reader.ReadString(body, "company_name"),
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            VatNumber = reader.ReadString(body, "vat_number"),
            FiscalCode = reader.ReadString(body, "fiscal_code"),
            UidNumber = reader.ReadString(body, "uid_number"),
            EoriNumber = reader.ReadString(body, "eori_number"),
            SdiCode = reader.ReadString(body, "sdi_code"),
            Pec = reader.ReadString(body, "pec"),
            DefaultIncoterm = reader.ReadString(body, "default_incoterm"),
            IsPublicAdministration = reader.ReadBoolean(body, "is_public_administration"),
            IsHealthcareEntity = reader.ReadBoolean(body, "is_healthcare_entity"),
            EbillOptInPreferred = reader.ReadBoolean(body, "ebill_opt_in_preferred"),
            DocumentLanguage = reader.ReadString(body, "document_language"),
            Iban = reader.ReadString(body, "iban"),
            QrIban = reader.ReadString(body, "qr_iban"),
            RegistrySource = reader.ReadString(body, "registry_source"),
            ReaNumberProvince = reader.ReadString(body, "rea_number_province"),
            ShareCapital = reader.ReadDecimal(body, "share_capital"),
            LegalForm = reader.ReadString(body, "legal_form"),
            VatActiveStatus = reader.ReadString(body, "vat_active_status"),
            RegistryLastVerifiedAt = reader.ReadDate(body, "registry_last_verified_at"),
            PaymentTermsDays = reader.ReadInt(body, "payment_terms_days"),
            PriceListId = reader.ReadGuid(body, "price_list_id"),
            PaymentTermId = reader.ReadGuid(body, "payment_term_id"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            HierarchyType = reader.ReadString(body, "hierarchy_type"),
            Address = ReadAddress(reader, body),
        };
        return new ContactPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveContactCommand> EnsureTypesAsync(SaveContactCommand command, IValidator<SaveContactCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The contact to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveContactCommand ToCommand(Guid? id) => _template with { Id = id };

    private static Optional<ContactAddressInput?> ReadAddress(JsonFieldReader reader, JsonElement body)
    {
        var address = reader.ReadObject(body, "address");
        if (!address.HasValue)
        {
            return default;
        }

        if (address.Value is null)
        {
            return new Optional<ContactAddressInput?>(value: null);
        }

        var node = body.GetProperty("address");
        return new Optional<ContactAddressInput?>(new ContactAddressInput(
            reader.ReadString(node, "street", "address.street").Value,
            reader.ReadString(node, "house_number", "address.house_number").Value,
            reader.ReadString(node, "postal_code", "address.postal_code").Value,
            reader.ReadString(node, "city", "address.city").Value,
            reader.ReadString(node, "state_canton", "address.state_canton").Value,
            reader.ReadString(node, "country", "address.country").Value));
    }
}
