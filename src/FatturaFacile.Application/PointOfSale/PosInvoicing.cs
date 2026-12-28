// <copyright file="PosInvoicing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The invoice a customer asks for at the counter, issued with the invoicing engine.</summary>
/// <param name="issuer">The invoice issuer.</param>
/// <param name="translator">The translator.</param>
public sealed class PosInvoicing(InvoiceIssuer issuer, ITranslator translator)
{
    /// <summary>Checks the customer carries what the document needs, before anything is stored.</summary>
    /// <param name="documentType">The document.</param>
    /// <param name="customer">The customer.</param>
    /// <exception cref="BusinessRuleViolationException">Customer data is missing.</exception>
    public static void EnsureCustomerFits(string documentType, Contact? customer)
    {
        if (PosDocumentTypes.JurisdictionOf(documentType) is null)
        {
            return;
        }

        if (customer is null)
        {
            throw new BusinessRuleViolationException("pos_customer_required", "A buyer is required.");
        }

        var italian = !string.Equals(documentType, PosDocumentTypes.SwissQrBill, StringComparison.Ordinal);
        if (italian && string.IsNullOrWhiteSpace(customer.VatNumber) && string.IsNullOrWhiteSpace(customer.FiscalCode))
        {
            throw new BusinessRuleViolationException("pos_customer_tax_id_required", "The buyer needs a VAT number or tax code.");
        }

        if (string.Equals(documentType, PosDocumentTypes.FatturaPa, StringComparison.Ordinal)
            && string.IsNullOrWhiteSpace(customer.SdiCode) && string.IsNullOrWhiteSpace(customer.Pec))
        {
            throw new BusinessRuleViolationException("pos_customer_sdi_required", "The buyer needs an SDI code or a certified e-mail.");
        }
    }

    /// <summary>Issues the invoice of an order; nothing is saved.</summary>
    /// <param name="draft">The priced cart.</param>
    /// <param name="settlement">Its payments.</param>
    /// <param name="orderNumber">The order number.</param>
    /// <param name="date">The sale date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    public Task<Guid> IssueAsync(PosOrderDraft draft, PosSettlement settlement, string orderNumber, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        ArgumentNullException.ThrowIfNull(settlement);
        return IssueCoreAsync(draft, settlement, orderNumber, date, cancellationToken);
    }

    private static string PaymentCode(PosSettlement settlement)
    {
        var main = settlement.Tenders.GroupBy(t => t.TenderType, StringComparer.Ordinal).OrderByDescending(g => g.Sum(t => t.Amount)).FirstOrDefault()?.Key;
        return main switch
        {
            PosTenderTypes.Cash => "MP01",
            PosTenderTypes.CardEft or PosTenderTypes.Twint => "MP08",
            _ => "MP05",
        };
    }

    private async Task<Guid> IssueCoreAsync(PosOrderDraft draft, PosSettlement settlement, string orderNumber, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(draft.DocumentType, PosDocumentTypes.CommercialDocument, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("pos_document_unavailable", "This document cannot be issued yet.");
        }

        var customer = draft.Customer!;
        var swiss = string.Equals(draft.DocumentType, PosDocumentTypes.SwissQrBill, StringComparison.Ordinal);
        var note = await translator.TranslateAsync(
            "pos_terminal.invoice_note",
            locale: null,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = orderNumber },
            cancellationToken).ConfigureAwait(false) ?? ("Till sale " + orderNumber);
        var drafts = draft.Lines
            .Select(l => new InvoiceLineDraft(l.Description, l.Quantity, l.UnitPriceNet, l.VatRate, l.DiscountPercent) { ProductId = l.ProductId })
            .ToList();
        var invoice = await issuer.IssueAsync(
            customer.Id,
            InvoiceTypes.Standard,
            date,
            swiss ? "CHF" : "EUR",
            created =>
            {
                created.SetFiscalFlags(swiss ? PosJurisdictions.Switzerland : PosJurisdictions.Italy, splitPayment: false, reverseCharge: false);
                created.SetDueDate(date);
                created.SetNotes(note);
                created.SetLocale(customer.DocumentLanguage);
                created.SetPaymentDetails(paymentTermId: null, PaymentCode(settlement), paymentTerms: null);
            },
            drafts,
            cancellationToken).ConfigureAwait(false);

        // Paid at the counter, unless part of it stays on the customer account.
        if (!settlement.Tenders.Any(t => string.Equals(t.TenderType, PosTenderTypes.CustomerAccount, StringComparison.Ordinal)))
        {
            invoice.ApplyCollected(invoice.AmountDue);
        }

        return invoice.Id;
    }
}
