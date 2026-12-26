// <copyright file="PartnerFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.MasterData;

/// <summary>The fields a merge can take from either partner, as invariant text.</summary>
public static class PartnerFields
{
    private const string Iban = "iban";
    private const string QrIban = "qr_iban";

    private static readonly Dictionary<string, Func<Contact, string?>> Readers = new(StringComparer.Ordinal)
    {
        ["company_name"] = c => c.CompanyName,
        ["first_name"] = c => c.FirstName,
        ["last_name"] = c => c.LastName,
        ["legal_type"] = c => c.LegalType,
        ["legal_form"] = c => c.LegalForm,
        ["country"] = c => c.Country,
        ["vat_number"] = c => c.VatNumber,
        ["uid_number"] = c => c.UidNumber,
        ["fiscal_code"] = c => c.FiscalCode,
        ["eori_number"] = c => c.EoriNumber,
        ["sdi_code"] = c => c.SdiCode,
        ["pec"] = c => c.Pec,
        ["email"] = c => c.Email,
        ["phone"] = c => c.Phone,
        [Iban] = c => c.Iban,
        [QrIban] = c => c.QrIban,
        ["payment_terms_days"] = c => c.PaymentTermsDays.ToString(CultureInfo.InvariantCulture),
        ["payment_term_id"] = c => c.PaymentTermId?.ToString(),
        ["price_list_id"] = c => c.PriceListId?.ToString(),
        ["document_language"] = c => c.DocumentLanguage,
        ["default_incoterm"] = c => c.DefaultIncoterm,
        ["rea_number_province"] = c => c.ReaNumberProvince,
        ["share_capital"] = c => c.ShareCapital?.ToString(CultureInfo.InvariantCulture),
        ["vat_active_status"] = c => c.VatActiveStatus,
        ["registry_source"] = c => c.RegistrySource,
        ["registry_last_verified_at"] = c => c.RegistryLastVerifiedAt?.ToString("O", CultureInfo.InvariantCulture),
    };

    /// <summary>Gets the field names.</summary>
    public static IReadOnlyCollection<string> Names => Readers.Keys;

    /// <summary>Reads every field.</summary>
    /// <param name="contact">The partner.</param>
    /// <returns>The values.</returns>
    public static IDictionary<string, string?> Read(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return Readers.ToDictionary(p => p.Key, p => p.Value(contact), StringComparer.Ordinal);
    }

    /// <summary>Hides a bank account.</summary>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <returns>The value to show.</returns>
    public static string? Mask(string field, string? value) =>
        string.Equals(field, Iban, StringComparison.Ordinal) || string.Equals(field, QrIban, StringComparison.Ordinal)
            ? PartnerText.MaskIban(value)
            : value;

    /// <summary>Writes every field.</summary>
    /// <param name="contact">The partner.</param>
    /// <param name="values">A value for every field.</param>
    public static void Write(Contact contact, IDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(contact);
        ArgumentNullException.ThrowIfNull(values);
        string? Value(string name) => string.IsNullOrWhiteSpace(values[name]) ? null : values[name];

        contact.ChangeCountry(Value("country") ?? contact.Country);
        contact.SetLegalProfile(Value("legal_type"), Value("company_name"), Value("first_name"), Value("last_name"));
        contact.SetChannels(Value("email"), Value("phone"));
        contact.SetFiscalIdentifiers(Value("vat_number"), Value("fiscal_code"), Value("uid_number"), Value("eori_number"));
        contact.SetInvoicing(Value("sdi_code"), Value("pec"), Value("default_incoterm"));
        contact.SetBanking(Value(Iban), Value(QrIban));
        contact.SetPaymentTermsDays(Value("payment_terms_days") is { } days ? int.Parse(days, CultureInfo.InvariantCulture) : null);
        contact.SetDocumentLanguage(Value("document_language"));
        contact.SetCommercialTerms(Id(Value("price_list_id")), Id(Value("payment_term_id")));
        contact.SetRegistry(
            Value("registry_source"),
            Value("rea_number_province"),
            Value("share_capital") is { } capital ? decimal.Parse(capital, CultureInfo.InvariantCulture) : null,
            Value("legal_form"),
            Value("vat_active_status"),
            Value("registry_last_verified_at") is { } at ? DateTime.Parse(at, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind) : null);
    }

    private static Guid? Id(string? value) => value is null ? null : Guid.Parse(value);
}
