// <copyright file="InvoicePrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Sales.QrBills;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Reads an invoice for the preview of an invoice template: the document, the billing address of the customer, the VAT breakdown, the legal
/// notices of the Italian courtesy copy, the Swiss QR-bill (when the data of the creditor can produce a valid one) and the stored FatturaPA XML.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="items">The invoice lines.</param>
/// <param name="contacts">The customers.</param>
/// <param name="addresses">The addresses of the customers.</param>
/// <param name="sdi">The SDI state of the invoices, with the stored XML.</param>
/// <param name="qrBills">Builds the QR-bill of an invoice.</param>
public sealed class InvoicePrintDocumentData(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> items,
    IRepository<Contact> contacts,
    IRepository<ContactAddress> addresses,
    IRepository<SdiInvoiceMetadata> sdi,
    InvoiceQrBillFactory qrBills) : IPrintDocumentData
{
    /// <inheritdoc/>
    public bool Supports(string documentType) => string.Equals(documentType, PrintDocumentTypes.Invoice, StringComparison.Ordinal);

    /// <inheritdoc/>
    public async Task<PrintRenderData?> LoadAsync(Guid documentId, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
        if (invoice is null)
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(invoice.ContactId, cancellationToken).ConfigureAwait(false);
        var address = PrintContactAddresses.Pick(await addresses.ListAsync(a => a.ContactId == invoice.ContactId, cancellationToken).ConfigureAwait(false));
        var rows = (await items.ListAsync(item => item.InvoiceId == documentId, cancellationToken).ConfigureAwait(false)).OrderBy(item => item.Position).ToList();
        var language = PrintRecipientLocale.Resolve(contact?.DocumentLanguage, invoice.Locale, contact?.Country);
        var values = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Document.Number"] = invoice.InvoiceNumber,
            ["Document.Date"] = PrintValueFormat.Date(invoice.Date),
            ["Document.DueDate"] = PrintValueFormat.Date(invoice.DueDate),
            ["Document.Type"] = invoice.InvoiceType,
            ["Document.Currency"] = invoice.Currency,
            ["Document.Language"] = language,
            ["Document.Notes"] = invoice.Notes ?? string.Empty,
            ["Document.SplitPayment"] = invoice.SplitPayment ? "1" : string.Empty,
            ["Document.ReverseCharge"] = invoice.ReverseCharge ? "1" : string.Empty,
            ["Document.StampDuty"] = invoice.StampDutyApplied ? "1" : string.Empty,
            ["Document.Totals.Net"] = PrintValueFormat.Money(invoice.TotalNet),
            ["Document.Totals.Discount"] = PrintValueFormat.Money(invoice.DiscountAmount),
            ["Document.Totals.Tax"] = PrintValueFormat.Money(invoice.TotalTax),
            ["Document.Totals.GrandTotal"] = PrintValueFormat.Money(invoice.TotalGross),
            ["Document.Totals.AmountDue"] = PrintValueFormat.Money(invoice.ReceivableAmount),
            ["Document.Totals.StampDutyAmount"] = invoice.StampDutyAmount is { } stamp ? PrintValueFormat.Money(stamp) : string.Empty,
            ["Document.Payment.Method"] = invoice.PaymentMethod ?? string.Empty,
            ["Document.Payment.Terms"] = invoice.PaymentTerms ?? string.Empty,
            ["Document.Payment.Iban"] = invoice.BankIban ?? string.Empty,
            ["Document.Payment.Reference"] = invoice.QrReference ?? string.Empty,
            ["Legal.CourtesyDisclaimer"] = ItalianCourtesyDdtComplianceStrategy.Disclaimer,
            ["Legal.SplitPaymentNotice"] = invoice.SplitPayment ? PrintLegalTexts.SplitPaymentNotice : string.Empty,
            ["Legal.StampDutyNotice"] = invoice.StampDutyApplied ? PrintLegalTexts.StampDutyNotice : string.Empty,
        };
        PrintContactValues.Apply(values, contact, address);
        PrintVatBreakdown.Apply(values, rows, invoice.VatNature);
        var lines = rows.ConvertAll(item => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Line.Position"] = item.Position.ToString(CultureInfo.InvariantCulture),
            ["Line.Description"] = item.Description,
            ["Line.Quantity"] = PrintValueFormat.Quantity(item.Quantity),
            ["Line.Unit"] = item.Uom,
            ["Line.UnitPrice"] = PrintValueFormat.Money(item.UnitPrice),
            ["Line.TaxRate"] = PrintValueFormat.Quantity(item.TaxRate),
            ["Line.Discount"] = PrintValueFormat.Quantity(item.DiscountPercentage),
            ["Line.Natura"] = item.TaxRate == 0m ? invoice.VatNature ?? string.Empty : string.Empty,
            ["Line.Total"] = PrintValueFormat.Money(item.LineTotal),
        });
        return new PrintRenderData(values, lines, language)
        {
            QrBill = await BuildQrBillAsync(invoice, cancellationToken).ConfigureAwait(false),
            Attachments = await XmlAttachmentsAsync(invoice, cancellationToken).ConfigureAwait(false),
        };
    }

    /// <summary>
    /// Builds the QR-bill of the invoice; a preview never stores the reference the factory derives.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bill, or <see langword="null"/> when the data cannot produce a valid one (a currency other than CHF and EUR, no outstanding amount, no account or address).</returns>
    private async Task<PrintQrBillData?> BuildQrBillAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        try
        {
            var bill = await qrBills.BuildAsync(invoice, cancellationToken).ConfigureAwait(false);
            return new PrintQrBillData(bill.Request, bill.Payload);
        }
        catch (BusinessRuleViolationException)
        {
            return null;
        }
        catch (EntityNotFoundException)
        {
            return null;
        }
    }

    private async Task<IReadOnlyList<PrintAttachment>> XmlAttachmentsAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var id = invoice.Id;
        var stored = (await sdi.ListAsync(metadata => metadata.InvoiceId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(stored?.XmlContent))
        {
            return [];
        }

        var name = string.IsNullOrWhiteSpace(stored.FileName) ? invoice.InvoiceNumber.Replace('/', '-') + ".xml" : stored.FileName;
        return [new PrintAttachment(name, "application/xml", Encoding.UTF8.GetBytes(stored.XmlContent))];
    }
}
