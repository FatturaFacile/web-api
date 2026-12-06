// <copyright file="IssueDdtInvoiceBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;

/// <summary>
/// Builds a DDT, a Lieferschein, an immediate or deferred summary invoice, a credit note or a debit note (Laravel
/// "IssueDdtAndDeferredInvoiceHandler"): computes the tax, sums the grouped DDTs of a deferred summary invoice (which are then
/// marked as invoiced), and sets the SDI document type, the number prefix and the Swiss QR reference.
/// </summary>
/// <param name="documents">The document repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class IssueDdtInvoiceBuilder(IRepository<SbcDdtInvoice> documents, ITenantCalendar calendar)
    : ISbcRecordBuilder<IssueDdtInvoiceCommand, SbcDdtInvoice>
{
    /// <summary>
    /// The kind of a deferred summary invoice.
    /// </summary>
    public const string DeferredSummary = "deferred_summary_invoice";

    private const string LieferscheinKind = "lieferschein_ch";
    private const string CreditNoteKind = "credit_note";
    private const string DebitNoteKind = "debit_note";
    private const string ImmediateKind = "immediate_invoice";
    private const string FrancCode = "CHF";
    private const decimal SwissRate = 8.1m;
    private const decimal ItalianRate = 22m;

    /// <summary>
    /// Gets the SDI document type of a document kind, if it has one.
    /// </summary>
    /// <param name="kind">The document kind.</param>
    /// <returns>The SDI type, or <see langword="null"/>.</returns>
    public static string? SdiTypeOf(string kind) => kind switch
    {
        DeferredSummary => "TD24",
        CreditNoteKind => "TD04",
        DebitNoteKind => "TD05",
        ImmediateKind => "TD01",
        _ => null,
    };

    /// <summary>
    /// Gets the prefix of the numbers of a document kind.
    /// </summary>
    /// <param name="kind">The document kind.</param>
    /// <returns>The prefix.</returns>
    public static string PrefixOf(string kind) => kind switch
    {
        LieferscheinKind => "LS-CH-",
        DeferredSummary => "FD-TD24-",
        CreditNoteKind => "NC-TD04-",
        DebitNoteKind => "ND-TD05-",
        ImmediateKind => "FT-",
        _ => "DDT-",
    };

    /// <inheritdoc/>
    public Task<SbcDdtInvoice> BuildAsync(IssueDdtInvoiceCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private async Task<SbcDdtInvoice> BuildCoreAsync(IssueDdtInvoiceCommand command, CancellationToken cancellationToken)
    {
        var kind = command.DocumentKind.Value!;
        var currency = (command.Currency.Value ?? (string.Equals(kind, LieferscheinKind, StringComparison.Ordinal) ? FrancCode : "EUR")).ToUpperInvariant();
        var grouped = command.GroupedDdtNumbers.Value ?? Array.Empty<string>();
        var net = SbcMoney.Normalize(command.TotalNet.Value ?? 0m);
        var rate = command.TaxRate.Value ?? (string.Equals(currency, FrancCode, StringComparison.Ordinal) ? SwissRate : ItalianRate);
        var tax = command.TotalTax.Value is { } sentTax ? SbcMoney.Normalize(sentTax) : SbcMoney.Percentage(net, rate);
        if (string.Equals(kind, DeferredSummary, StringComparison.Ordinal) && grouped.Count > 0 && command.TotalNet.Value is null)
        {
            (net, tax) = await SumGroupedAsync(grouped, cancellationToken).ConfigureAwait(false);
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new SbcDdtInvoice
        {
            DossierId = command.DossierId.Value,
            SalesOrderId = command.SalesOrderId.Value,
            RelatedDocumentId = command.RelatedDocumentId.Value,
            DocumentKind = kind,
            DocumentNumber = command.DocumentNumber.Value ?? SbcCodes.Next(PrefixOf(kind), 6),
            SdiDocType = SdiTypeOf(kind),
            QrBillReference = string.Equals(currency, FrancCode, StringComparison.Ordinal) ? FiscalIdentity.BuildSwissQrReference(SbcCodes.QrSeed()) : null,
            GroupedDdtNumbers = JsonSerializer.Serialize(grouped),
            IsDropShipping = command.IsDropShipping.Value ?? false,
            DropShipSupplierName = command.DropShipSupplierName.Value,
            Currency = currency,
            TotalNet = SbcMoney.ToCents(net),
            TotalTax = SbcMoney.ToCents(tax),
            TotalGross = SbcMoney.ToCents(SbcMoney.Normalize(net + tax)),
            IssueDate = command.IssueDate.Value ?? today,
            Status = "issued",
        };
    }

    private async Task<(decimal Net, decimal Tax)> SumGroupedAsync(IReadOnlyList<string> numbers, CancellationToken cancellationToken)
    {
        var net = 0m;
        var tax = 0m;
        foreach (var document in await documents.ListAsync(d => numbers.Contains(d.DocumentNumber), cancellationToken).ConfigureAwait(false))
        {
            net += document.TotalNet;
            tax += document.TotalTax;
            document.MarkInvoicedDeferred();
            documents.Update(document);
        }

        return (SbcMoney.Normalize(net), SbcMoney.Normalize(tax));
    }
}
