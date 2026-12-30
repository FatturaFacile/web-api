// <copyright file="PartnerSignature.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.MasterData;

/// <summary>The comparable keys of a partner.</summary>
public sealed class PartnerSignature
{
    private PartnerSignature(string? vat, string? uid, string? taxCode, string? iban, string? email, string? phone, string name)
    {
        VatKeys = [.. new[] { VatKey(vat), VatKey(uid) }.OfType<string>().Distinct(StringComparer.Ordinal)];
        TaxCode = Contact.NormalizeIdentifier(taxCode);
        Iban = Contact.NormalizeIdentifier(iban);
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Domain = PartnerText.CompanyDomain(Email);
        Phone = PartnerText.PhoneKey(phone);
        Name = PartnerText.NormalizeName(name);
        Trigrams = PartnerText.Trigrams(Name);
        Phonetic = PartnerText.Phonetic(Name);
    }

    /// <summary>Gets the VAT and UID keys.</summary>
    public IReadOnlyList<string> VatKeys { get; }

    /// <summary>Gets the tax code.</summary>
    public string? TaxCode { get; }

    /// <summary>Gets the bank account.</summary>
    public string? Iban { get; }

    /// <summary>Gets the email.</summary>
    public string? Email { get; }

    /// <summary>Gets the company email domain.</summary>
    public string? Domain { get; }

    /// <summary>Gets the phone key.</summary>
    public string? Phone { get; }

    /// <summary>Gets the normalized name.</summary>
    public string Name { get; }

    /// <summary>Gets the name trigrams.</summary>
    public IReadOnlySet<string> Trigrams { get; }

    /// <summary>Gets the phonetic code of the name.</summary>
    public string Phonetic { get; }

    /// <summary>The keys of a stored partner.</summary>
    /// <param name="contact">The partner.</param>
    /// <returns>The keys.</returns>
    public static PartnerSignature From(Contact contact)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return new PartnerSignature(contact.VatNumber, contact.UidNumber, contact.FiscalCode, contact.Iban, contact.Email, contact.Phone, contact.DisplayName);
    }

    /// <summary>The keys of a record about to be saved.</summary>
    /// <param name="command">The record.</param>
    /// <returns>The keys.</returns>
    public static PartnerSignature From(DetectDuplicatesCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        var name = string.IsNullOrWhiteSpace(command.CompanyName) ? $"{command.FirstName} {command.LastName}" : command.CompanyName;
        return new PartnerSignature(command.VatNumber, command.UidNumber, command.FiscalCode, command.Iban, command.Email, command.Phone, name);
    }

    private static string? VatKey(string? value)
    {
        var digits = new string([.. (value ?? string.Empty).Where(char.IsAsciiDigit)]);
        return digits.Length >= 8 ? digits : null;
    }
}
