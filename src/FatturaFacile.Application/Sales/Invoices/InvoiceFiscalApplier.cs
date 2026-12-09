// <copyright file="InvoiceFiscalApplier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Tax;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Derives the virtual stamp duty and the ENASARCO contribution of an Italian sales document (Laravel
/// "InvoiceFiscalService::apply" and "applyToCreditNote"). Proformas, documents of another jurisdiction and self-invoices are
/// left untouched. A credit note takes back the share of the ENASARCO contribution of its invoice and never bears stamp duty.
/// Running it again on the same document gives the same figures.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="enasarco">The ENASARCO figures.</param>
public sealed class InvoiceFiscalApplier(
    IRepository<Invoice> invoices,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    EnasarcoYearService enasarco)
{
    /// <summary>The error key of a document that cannot be issued.</summary>
    public const string InvoiceField = "invoice";

    /// <summary>The message of a VAT nature on a document that charges VAT.</summary>
    public const string NatureWithVatMessage = "A VAT nature cannot stand next to a VAT rate: zero the rate of the lines or remove the nature.";

    /// <summary>The message of nature N3.5 without a declaration of intent.</summary>
    public const string DeclarationNatureMessage = "Nature N3.5 needs a declaration of intent.";

    /// <summary>The message of a credit note stating a contribution its invoice does not carry.</summary>
    public const string CreditNoteAdjustmentMessage = "Pension fund, withholding and Enasarco are not supported on a credit note.";

    private const string DeclarationNature = "N3.5";
    private const string ZeroRateNatureSetting = "sdi_zero_rate_nature";
    private const string AgentTypeSetting = "enasarco_agent_type";
    private const decimal FullPercent = 100m;
    private const int RatioScale = 10;

    /// <summary>
    /// Derives the fiscal charges of a document and replaces its VAT and grand total when they apply.
    /// </summary>
    /// <param name="invoice">The invoice, with the totals of its lines already stored.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the document carries its charges.</returns>
    /// <exception cref="RequestValidationException">The document cannot be issued.</exception>
    public Task ApplyAsync(Invoice invoice, IReadOnlyList<InvoiceTaxLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        if (invoice.IsProforma || !string.Equals(invoice.Jurisdiction, Invoice.JurisdictionItaly, StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        var sale = invoice.IsSelfInvoice ? Task.CompletedTask : null;
        return invoice.IsCreditNote
            ? ApplyToCreditNoteAsync(invoice, cancellationToken)
            : sale ?? ApplyToSaleAsync(invoice, lines, cancellationToken);
    }

    private static RequestValidationException Refuse(string message) => RequestValidationException.ForField(InvoiceField, message);

    private static void TakeBackShare(Invoice creditNote, Invoice original)
    {
        // Laravel computes the share with ten decimals, truncated, before rounding each amount to the cent.
        var ratio = Math.Min(1m, Math.Round(creditNote.TotalNet / original.TotalNet, RatioScale, MidpointRounding.ToZero));
        creditNote.SetFiscalOptions(creditNote.StampDutyApplied, creditNote.StampDutyCharged, enasarcoEnabled: true, original.EnasarcoAgentType);
        creditNote.RecordEnasarco(
            DocumentTotalsCalculator.Round(original.EnasarcoBase.GetValueOrDefault() * ratio),
            original.EnasarcoPercent.GetValueOrDefault(),
            DocumentTotalsCalculator.Round(original.EnasarcoAmount * ratio));
        creditNote.ApplyFiscalTotals(creditNote.TotalTax, creditNote.TotalGross);
    }

    private static string? Setting(Tenant? tenant, string key) =>
        tenant?.Settings is { } settings && settings.TryGetValue(key, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static void EnsureConsistentNature(Invoice invoice, IReadOnlyList<InvoiceTaxLine> lines)
    {
        if (invoice.VatNature is null)
        {
            return;
        }

        if (lines.Any(line => line.TaxRate != 0m))
        {
            throw Refuse(NatureWithVatMessage);
        }

        if (string.Equals(invoice.VatNature, DeclarationNature, StringComparison.Ordinal) && invoice.DeclarationOfIntentId is null)
        {
            throw Refuse(DeclarationNatureMessage);
        }
    }

    private async Task ApplyToSaleAsync(Invoice invoice, IReadOnlyList<InvoiceTaxLine> lines, CancellationToken cancellationToken)
    {
        // A document without lines has nothing to derive the charges from: its stored totals stay.
        if (lines.Count == 0)
        {
            return;
        }

        EnsureConsistentNature(invoice, lines);
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var flatRate = string.Equals(TenantFiscalPreferences.From(tenant).Regime, ItalianFiscalCatalog.FlatRateRegime, StringComparison.Ordinal);
        var declared = !flatRate && !invoice.SplitPayment && invoice.DeclarationOfIntentId is not null;
        var nature = invoice.VatNature ?? Setting(tenant, ZeroRateNatureSetting);
        var automaticStampDuty = flatRate || declared || (nature is not null && ItalianFiscalCatalog.StampDutyNatureCodes.Contains(nature, StringComparer.Ordinal));
        if (!automaticStampDuty && !invoice.EnasarcoEnabled && !invoice.StampDutyApplied)
        {
            return;
        }

        var net = DocumentTotalsCalculator.Round(lines.Sum(line => line.Net));
        var tax = DocumentTotalsCalculator.Round(lines
            .GroupBy(line => line.TaxRate)
            .Sum(group => DocumentTotalsCalculator.Round(DocumentTotalsCalculator.Round(group.Sum(line => line.Net)) * group.Key / FullPercent)));
        if (invoice.EnasarcoEnabled)
        {
            await ApplyEnasarcoAsync(invoice, tenant, net, cancellationToken).ConfigureAwait(false);
        }

        var withoutVat = lines.Where(line => line.TaxRate == 0m).Sum(line => line.Net);
        var due = automaticStampDuty && withoutVat > ItalianFiscalCatalog.StampDutyThreshold;
        if (due || invoice.StampDutyApplied)
        {
            invoice.RecordStampDuty(invoice.StampDutyAmount ?? ItalianFiscalCatalog.StampDutyAmount);
        }

        var charged = invoice.StampDutyApplied && invoice.StampDutyCharged ? invoice.StampDutyAmount.GetValueOrDefault() : 0m;
        invoice.ApplyFiscalTotals(tax, DocumentTotalsCalculator.Round(net + tax + charged));
    }

    private async Task ApplyEnasarcoAsync(Invoice invoice, Tenant? tenant, decimal net, CancellationToken cancellationToken)
    {
        var agentType = invoice.EnasarcoAgentType ?? Setting(tenant, AgentTypeSetting);
        invoice.SetFiscalOptions(invoice.StampDutyApplied, invoice.StampDutyCharged, enasarcoEnabled: true, agentType);
        var year = invoice.Date.Year;
        var limits = (agentType is null ? null : await enasarco.EmissionLimitsAsync(year, agentType, cancellationToken).ConfigureAwait(false))
            ?? throw Refuse(string.Create(
                System.Globalization.CultureInfo.InvariantCulture,
                $"No Enasarco parameters for {year} and this agent type: enter them with their source first."));

        // The ceiling and the minimum of the year follow what the issued documents to the same principal already took.
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var contactId = invoice.ContactId;
        var invoiceId = invoice.Id;
        var ofYear = await invoices.ListAsync(
            i => i.ContactId == contactId && i.EnasarcoEnabled && i.Date >= first && i.Date <= last,
            cancellationToken).ConfigureAwait(false);
        var issued = ofYear.Where(i => i.Id != invoiceId && string.Equals(i.Status, InvoiceStatuses.Posted, StringComparison.Ordinal)).ToList();
        var subject = issued.Sum(i => (i.IsCreditNote ? -1m : 1m) * i.EnasarcoBase.GetValueOrDefault());
        var contributed = issued.Sum(i => (i.IsCreditNote ? -1m : 1m) * i.EnasarcoAmount);

        var commissions = DocumentTotalsCalculator.Round(Math.Min(net, Math.Max(0m, limits.AnnualMaximumCommission - subject)));
        var amount = ItalianFiscalCalculator.EnasarcoContributionAmount(commissions, limits.Rate, limits.AnnualMinimum, contributed);
        invoice.RecordEnasarco(commissions, limits.Rate, DocumentTotalsCalculator.Round(amount));
    }

    private async Task ApplyToCreditNoteAsync(Invoice creditNote, CancellationToken cancellationToken)
    {
        var original = creditNote.RelatedInvoiceId is { } id
            ? await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        // A credit note of a split payment invoice is split payment too: the invoice left only the net on the receivable.
        if (original is { SplitPayment: true } && !creditNote.SplitPayment)
        {
            creditNote.SetFiscalFlags(creditNote.Jurisdiction, splitPayment: true, creditNote.ReverseCharge);
            creditNote.ApplyFiscalTotals(creditNote.TotalTax, creditNote.TotalGross);
        }

        if (original is not { EnasarcoEnabled: true })
        {
            if (creditNote.EnasarcoEnabled)
            {
                throw Refuse(CreditNoteAdjustmentMessage);
            }

            return;
        }

        if (original.TotalNet > 0m && original.EnasarcoAmount > 0m)
        {
            TakeBackShare(creditNote, original);
        }
    }
}
