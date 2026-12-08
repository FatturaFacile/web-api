// <copyright file="SdiMasterDataRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The checks a file must pass before it is built: the writer has no placeholders.
/// </summary>
public static class SdiMasterDataRules
{
    private const string SdiMailbox = "@pec.fatturapa.it";

    /// <summary>
    /// The missing master data, whatever the channel.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The messages, empty when nothing is missing.</returns>
    public static IReadOnlyList<string> Errors(FatturaPaSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var errors = new List<string>();
        var profile = source.Profile;

        if (string.IsNullOrWhiteSpace(source.Tenant.VatNumber))
        {
            errors.Add("The VAT number of the company is missing.");
        }

        foreach (var (field, value) in new[] { ("street", profile.Street), ("postal_code", profile.PostalCode), ("city", profile.City) })
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errors.Add($"The company address field {field} is missing.");
            }
        }

        AddCounterpartyErrors(source, errors);

        if (source.Items.Any(i => i.TaxRate == 0m) && source.NatureOf(0m) is null)
        {
            errors.Add("Zero-rated lines need a VAT nature: set it on the SDI channel of the company.");
        }

        return errors;
    }

    /// <summary>
    /// The additional limits of the certified mail channel.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <returns>The messages.</returns>
    public static IReadOnlyList<string> CertifiedMailErrors(FatturaPaSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        var errors = new List<string>();
        if (string.Equals(source.TransmissionFormat, "FPA12", StringComparison.Ordinal))
        {
            errors.Add("Invoices for public administrations need a qualified signature: use an API provider.");
        }

        if (source.Contact.Pec?.EndsWith(SdiMailbox, StringComparison.OrdinalIgnoreCase) == true)
        {
            errors.Add("The customer certified address cannot be a mailbox of SDI.");
        }

        if (source.Tenant.SdiPecFirstSentAt is not null && string.IsNullOrWhiteSpace(source.Tenant.SdiPecAddress))
        {
            errors.Add("SDI has not assigned the dedicated address yet: wait for its answer to the first file.");
        }

        return errors;
    }

    /// <summary>
    /// Fails when master data is missing.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <exception cref="Exceptions.RequestValidationException">Something is missing.</exception>
    public static void EnsureComplete(FatturaPaSource source)
    {
        var errors = Errors(source);
        if (errors.Count > 0)
        {
            throw SdiErrors.Invoice(errors);
        }
    }

    /// <summary>
    /// The other party of the file: the customer, or the supplier on a self-invoice it integrates.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="errors">The messages collected so far.</param>
    private static void AddCounterpartyErrors(FatturaPaSource source, List<string> errors)
    {
        if (source.IsSelfInvoice && !source.SwapsParties)
        {
            return;
        }

        var contact = source.Contact;
        var noVat = string.IsNullOrWhiteSpace(contact.VatNumber);
        if (source.SwapsParties && noVat)
        {
            errors.Add("The supplier needs a VAT number on a self-invoice.");
        }

        if (!source.SwapsParties && noVat && string.IsNullOrWhiteSpace(contact.FiscalCode))
        {
            errors.Add("The customer needs a VAT number or a fiscal code.");
        }

        if (source.Address is null)
        {
            errors.Add(source.SwapsParties ? "The supplier needs a complete billing address on a self-invoice." : "The customer needs a complete billing address.");
        }
    }
}
