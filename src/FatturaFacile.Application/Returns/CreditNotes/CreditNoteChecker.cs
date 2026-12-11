// <copyright file="CreditNoteChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Previews the credit note of a customer return (Laravel "CreditNoteFiscalControlService::check"): the Italian limit of one year
/// to recover the VAT of a commercial return, the Swiss traceability notice, the lines and the totals.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="returnLines">The lines of the customer returns.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="translator">The translator.</param>
public sealed class CreditNoteChecker(
    IRepository<Invoice> invoices,
    IRepository<CustomerReturnLine> returnLines,
    IRepository<ReturnReasonCode> reasons,
    ITenantCalendar calendar,
    ITranslator translator)
{
    /// <summary>
    /// Checks the credit note of a return.
    /// </summary>
    /// <param name="customerReturn">The customer return.</param>
    /// <param name="creditDate">The date of the credit note (default today).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check, and the original invoice.</returns>
    public Task<(CreditNoteCheckDto Check, Invoice Original)> CheckAsync(CustomerReturn customerReturn, DateOnly? creditDate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customerReturn);
        return CheckCoreAsync(customerReturn, creditDate, cancellationToken);
    }

    private async Task<(CreditNoteCheckDto Check, Invoice Original)> CheckCoreAsync(CustomerReturn customerReturn, DateOnly? creditDate, CancellationToken cancellationToken)
    {
        var original = (customerReturn.InvoiceId is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null)
            ?? throw ReturnsErrors.CreditNoteNeedsInvoice();

        var jurisdiction = CreditNoteFiscalCalculator.JurisdictionOf(original);
        var target = creditDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var days = Math.Max(0, target.DayNumber - original.Date.DayNumber);
        var overYear = CreditNoteFiscalCalculator.OverOneYear(original.Date, target);
        var reason = (await reasons.ListAsync(r => r.Code == customerReturn.ReasonCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var commercial = CreditNoteFiscalCalculator.IsCommercial(customerReturn.ReasonCode, reason);
        var italian = string.Equals(jurisdiction, Invoice.JurisdictionItaly, StringComparison.Ordinal);
        var blocked = italian && overYear && commercial;
        var rows = await returnLines.ListAsync(l => l.CustomerReturnId == customerReturn.Id, cancellationToken).ConfigureAwait(false);
        var (lines, totals) = CreditNoteFiscalCalculator.Compute([.. rows.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)], blocked, customerReturn.RestockingFeeAmount);
        var swiss = string.Equals(jurisdiction, Invoice.JurisdictionSwitzerland, StringComparison.Ordinal);
        string? warning = null;
        string? warningCode = null;
        if (blocked)
        {
            warningCode = CreditNoteFiscalCalculator.ItalianWarning;
            warning = await WarnAsync("returns.credit_note.art26_over_one_year", "Art. 26 DPR 633/72: over one year since the invoice; the VAT cannot be recovered and a credit note with nature N2.2 is proposed.", original, days, cancellationToken).ConfigureAwait(false);
        }
        else if (swiss)
        {
            warningCode = CreditNoteFiscalCalculator.SwissWarning;
            warning = await WarnAsync("returns.credit_note.art41_liva_notice", "Switzerland, Art. 41 LIVA: keep the documentary traceability of the reduction against the original invoice.", original, days, cancellationToken).ConfigureAwait(false);
        }

        var check = new CreditNoteCheckDto(
            customerReturn.Id,
            customerReturn.RmaNumber,
            jurisdiction,
            original.Id,
            original.InvoiceNumber,
            original.Date,
            target,
            days,
            overYear,
            commercial,
            !blocked,
            italian ? CreditNoteFiscalCalculator.ItalianCreditNoteType : "credit_note",
            blocked ? CreditNoteFiscalCalculator.NaturaWithoutRecovery : null,
            blocked ? 0m : null,
            warningCode,
            warning,
            new CreditNoteLinkedDocumentDto(original.InvoiceNumber, original.Date, customerReturn.RmaNumber),
            totals,
            lines);
        return (check, original);
    }

    private async Task<string> WarnAsync(string key, string fallback, Invoice original, int days, CancellationToken cancellationToken)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["invoice"] = original.InvoiceNumber,
            ["date"] = original.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["days"] = days,
        };
        return await translator.TranslateAsync(key, locale: null, parameters, cancellationToken).ConfigureAwait(false) ?? fallback;
    }
}
