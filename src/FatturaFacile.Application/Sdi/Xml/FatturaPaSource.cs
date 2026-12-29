// <copyright file="FatturaPaSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Everything the FatturaPA file of a sales invoice is built from.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Tenant">The issuer.</param>
/// <param name="Contact">The counterparty.</param>
public sealed record FatturaPaSource(Invoice Invoice, Tenant Tenant, Contact Contact)
{
    private const string PublicAdministrationFormat = "FPA12";
    private const string PrivateFormat = "FPR12";
    private const int OfficeCodeLength = 6;

    /// <summary>Gets the billing address of the counterparty.</summary>
    public ContactAddress? Address { get; init; }

    /// <summary>Gets a value indicating whether the document, or the one it corrects, is internal and never transmitted.</summary>
    public bool ExcludedFromSdi { get; init; }

    /// <summary>Gets the lines in their order.</summary>
    public IReadOnlyList<InvoiceItem> Items { get; init; } = [];

    /// <summary>Gets the payment schedule.</summary>
    public IReadOnlyList<InvoiceInstallment> Installments { get; init; } = [];

    /// <summary>Gets the declaration of intent of the invoice.</summary>
    public DeclarationOfIntent? Declaration { get; init; }

    /// <summary>Gets the received or corrected document the invoice refers to.</summary>
    public LinkedDocumentReference? Linked { get; init; }

    /// <summary>Gets the advance invoices deducted by the lines.</summary>
    public IReadOnlyList<LinkedDocumentReference> Advances { get; init; } = [];

    /// <summary>Gets the delivery notes billed by the lines.</summary>
    public IReadOnlyList<LinkedDocumentReference> DeliveryNotes { get; init; } = [];

    /// <summary>
    /// Gets the FatturaPA document type: TD04 for a credit note, the stated type, TD02 for a deposit, otherwise TD01.
    /// </summary>
    public string DocumentType
    {
        get
        {
            var derived = Invoice.IsDeposit ? "TD02" : "TD01";
            var chosen = string.IsNullOrEmpty(Invoice.DocumentType) ? derived : Invoice.DocumentType;
            return Invoice.IsCreditNote ? "TD04" : chosen;
        }
    }

    /// <summary>Gets a value indicating whether the tenant is the recipient of the file.</summary>
    public bool IsSelfInvoice => FiscalDocumentTypes.IsSelfInvoice(DocumentType);

    /// <summary>Gets a value indicating whether the counterparty is the cedente of the file.</summary>
    public bool SwapsParties => FiscalDocumentTypes.SwapsParties(DocumentType);

    /// <summary>Gets the settings of the issuer.</summary>
    public SdiTenantProfile Profile => SdiTenantProfile.From(Tenant);

    /// <summary>
    /// Gets the transmission format: FPA12 for a public administration, recognised by the flag or by a six character
    /// office code, unless the file comes back to the tenant itself.
    /// </summary>
    public string TransmissionFormat =>
        !IsSelfInvoice && (Contact.IsPublicAdministration || Contact.SdiCode?.Trim().Length == OfficeCodeLength)
            ? PublicAdministrationFormat
            : PrivateFormat;

    /// <summary>
    /// The VAT nature of a line, <see langword="null"/> when it carries VAT.
    /// </summary>
    /// <param name="rate">The rate of the line.</param>
    /// <returns>The nature.</returns>
    public string? NatureOf(decimal rate)
    {
        if (Invoice.ReverseCharge)
        {
            return "N6.9";
        }

        if (rate != 0m)
        {
            return null;
        }

        var ordinary = Invoice.DeclarationOfIntentId is not null ? "N3.5" : Invoice.VatNature ?? Profile.ZeroRateNature;
        return Profile.IsFlatRate ? "N2.2" : ordinary;
    }
}
