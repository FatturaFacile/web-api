// <copyright file="GetInvoiceMatchGrIrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Handles <see cref="GetInvoiceMatchGrIrQuery"/> (Laravel "GrIrAccountingService::forRun"): reads the accrual entries of the goods
/// receipts of the order of the run and the entries of its supplier document, and reports what is accrued, cleared and still open on
/// the GR/IR clearing account 2010.
/// </summary>
/// <param name="reader">The run reader.</param>
/// <param name="receipts">The goods receipts.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="accounts">The chart of accounts.</param>
public sealed class GetInvoiceMatchGrIrQueryHandler(
    InvoiceMatchReader reader,
    IRepository<PurchaseReceipt> receipts,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts) : IRequestHandler<GetInvoiceMatchGrIrQuery, InvoiceMatchGrIrDto>
{
    private const string ClearingAccountCode = "2010";

    /// <inheritdoc/>
    public Task<InvoiceMatchGrIrDto> Handle(GetInvoiceMatchGrIrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static InvoiceMatchGrIrEntryDto Row(JournalEntry entry, IReadOnlyList<InvoiceMatchGrIrLineDto> rows, decimal amount, Guid? receiptId, string? receiptNumber) =>
        new(entry.Id, entry.EntryNumber, entry.PostingDate, entry.Status, entry.Description, rows, ProcurementDecimal.Text(amount), receiptId, receiptNumber);

    private async Task<InvoiceMatchGrIrDto> HandleCoreAsync(GetInvoiceMatchGrIrQuery request, CancellationToken cancellationToken)
    {
        var run = await reader.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = run.PurchaseOrderId;
        var received = orderId is null
            ? []
            : await receipts.ListAsync(r => r.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var receiptIds = received.Select(r => r.Id).ToList();
        var invoiceId = run.PassiveInvoiceId;
        string[] documentSources = [JournalTypes.VendorInvoiceSource, JournalTypes.VendorCreditNoteSource];
        var accruals = await entries.ListAsync(
            e => e.SourceDocumentType == JournalTypes.GoodsReceiptSource && e.SourceDocumentId != null && receiptIds.Contains(e.SourceDocumentId.Value),
            cancellationToken).ConfigureAwait(false);
        var documents = await entries.ListAsync(
            e => e.SourceDocumentId == invoiceId && documentSources.Contains(e.SourceDocumentType),
            cancellationToken).ConfigureAwait(false);
        var found = accruals.Concat(documents)
            .OrderBy(e => e.PostingDate)
            .ThenBy(e => e.CreatedAt)
            .ToList();
        var entryIds = found.ConvertAll(e => e.Id);
        var entryLines = await lines.ListAsync(l => entryIds.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);
        var accountIds = entryLines.Select(l => l.AccountId).Distinct().ToList();
        var chart = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);

        var accrued = 0m;
        var cleared = 0m;
        List<InvoiceMatchGrIrEntryDto> receiptRows = [];
        InvoiceMatchGrIrEntryDto? invoiceRow = null;
        foreach (var entry in found)
        {
            var own = entryLines.Where(l => l.JournalEntryId == entry.Id).OrderBy(l => l.LineNumber).ToList();
            var rows = own.ConvertAll(l => new InvoiceMatchGrIrLineDto(
                    chart[l.AccountId].AccountCode,
                    chart[l.AccountId].Name,
                    ProcurementDecimal.Text(l.DebitAmount),
                    ProcurementDecimal.Text(l.CreditAmount),
                    l.Description));
            var movement = own.Sum(l => string.Equals(chart[l.AccountId].AccountCode, ClearingAccountCode, StringComparison.Ordinal) ? l.CreditAmount - l.DebitAmount : 0m);
            if (string.Equals(entry.SourceDocumentType, JournalTypes.GoodsReceiptSource, StringComparison.Ordinal))
            {
                accrued += movement;
                var receipt = received.SingleOrDefault(r => r.Id == entry.SourceDocumentId);
                receiptRows.Add(Row(entry, rows, movement, entry.SourceDocumentId, receipt?.ReceiptNumber));
                continue;
            }

            cleared -= movement;
            invoiceRow = Row(entry, rows, -movement, receiptId: null, receiptNumber: null);
        }

        return new InvoiceMatchGrIrDto(
            run.Currency,
            ProcurementDecimal.Text(run.GrIrAmount),
            ProcurementDecimal.Text(run.PriceVarianceAmount),
            ProcurementDecimal.Text(accrued),
            ProcurementDecimal.Text(cleared),
            ProcurementDecimal.Text(accrued - cleared),
            receiptRows,
            invoiceRow);
    }
}
