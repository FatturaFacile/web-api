// <copyright file="RmaFiscalAdviceResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.CreditNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Resolves the fiscal treatment of the refund of a return (Laravel "FiscalAdviceResolver").
/// Italy: the credit note is a TD04 that links the original invoice; for a commercial return (customer remorse) the VAT variation is lost
/// once one year has passed (Art. 26 DPR 633/72), so the credit note is issued outside the VAT recovery (nature N2.2, rate 0).
/// Switzerland: a Gutschrift that references the original invoice (Art. 41 MWSTG documentary traceability).
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="translator">The translator.</param>
public sealed class RmaFiscalAdviceResolver(IRepository<Invoice> invoices, ITenantCalendar calendar, ITranslator translator)
{
    /// <summary>The code of the Swiss traceability warning.</summary>
    public const string SwissWarning = "CH_MWST_TRACEABILITY";

    /// <summary>
    /// Resolves the treatment.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="hasCommercialCreditLine">Whether a commercial line is refunded by credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The treatment.</returns>
    public Task<RmaFiscalAdvice> ResolveAsync(RmaAuthorization rma, bool hasCommercialCreditLine, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        return ResolveCoreAsync(rma, hasCommercialCreditLine, cancellationToken);
    }

    private async Task<RmaFiscalAdvice> ResolveCoreAsync(RmaAuthorization rma, bool hasCommercialCreditLine, CancellationToken cancellationToken)
    {
        var invoice = rma.OriginalSalesInvoiceId is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
        if (invoice is null)
        {
            return new RmaFiscalAdvice(rma.FiscalCountry, RmaFiscalAdvice.DocumentNone, OriginalDocumentNumber: null, OriginalDocumentDate: null, DaysElapsed: 0, Art26OneYearExceeded: false, VatRecoverable: true, Natura: null, WarningCode: null, WarningMessage: null, new Dictionary<string, string?>(StringComparer.Ordinal));
        }

        var country = CreditNoteFiscalCalculator.JurisdictionOf(invoice);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var days = Math.Max(0, today.DayNumber - invoice.Date.DayNumber);
        var exceeded = CreditNoteFiscalCalculator.OverOneYear(invoice.Date, today);
        var date = invoice.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var linked = new Dictionary<string, string?>(StringComparer.Ordinal) { ["id_documento"] = invoice.InvoiceNumber, ["data"] = date, ["rma_number"] = rma.RmaNumber };
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice"] = invoice.InvoiceNumber, ["date"] = date, ["days"] = days };
        if (string.Equals(country, Invoice.JurisdictionSwitzerland, StringComparison.Ordinal))
        {
            var notice = await Translate("rma_engine.fiscal.ch_mwst_notice", "Switzerland, Art. 41 MWSTG: keep the documentary traceability of the reduction against the invoice :invoice.", parameters, cancellationToken).ConfigureAwait(false);
            return new RmaFiscalAdvice(country, RmaFiscalAdvice.DocumentGutschrift, invoice.InvoiceNumber, invoice.Date, days, Art26OneYearExceeded: false, VatRecoverable: true, Natura: null, SwissWarning, notice, linked);
        }

        var blocked = exceeded && hasCommercialCreditLine;
        var warning = blocked
            ? await Translate("rma_engine.fiscal.art26_over_one_year", "Art. 26 DPR 633/72: more than one year since the invoice :invoice of :date; the VAT cannot be recovered and a credit note with nature N2.2 is proposed.", parameters, cancellationToken).ConfigureAwait(false)
            : null;
        return new RmaFiscalAdvice(
            country,
            RmaFiscalAdvice.DocumentTd04,
            invoice.InvoiceNumber,
            invoice.Date,
            days,
            exceeded,
            !blocked,
            blocked ? CreditNoteFiscalCalculator.NaturaWithoutRecovery : null,
            blocked ? CreditNoteFiscalCalculator.ItalianWarning : null,
            warning,
            linked);
    }

    private async Task<string> Translate(string key, string fallback, Dictionary<string, object?> parameters, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false);
        return text ?? fallback.Replace(":invoice", (string)parameters["invoice"]!, StringComparison.Ordinal).Replace(":date", (string)parameters["date"]!, StringComparison.Ordinal);
    }
}
