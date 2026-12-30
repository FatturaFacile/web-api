// <copyright file="SettlementDeductions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The advance invoices a final settlement deducts (Laravel "FinalSettlementService::deductions" and "recordDeductions"): per advance
/// invoice and VAT rate, what is still open of it, and the bookkeeping of what the final invoice took back.
/// </summary>
/// <param name="links">The links.</param>
/// <param name="vatLines">The VAT lines of the links.</param>
/// <param name="invoiceItems">The lines of the invoices.</param>
/// <param name="deductionLines">The deduction lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SettlementDeductions(
    IRepository<DownPaymentLink> links,
    IRepository<DownPaymentLinkVatLine> vatLines,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<FinalSettlementDeductionLine> deductionLines,
    IUnitOfWork unitOfWork)
{
    /// <summary>Gets the deduction rows of a chain: per advance invoice and VAT rate, what is still open of it.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows, oldest advance first.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">An advance invoice has no line at a VAT rate to deduct.</exception>
    public async Task<IReadOnlyList<DeductionRow>> ComputeAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        var advances = await links.ListAsync(
            l => l.ChainId == chain.Id && l.LinkType == LinkTypes.AdvanceInvoiceTd02 && (l.Status == LinkStatuses.Issued || l.Status == LinkStatuses.PartiallyCredited),
            cancellationToken).ConfigureAwait(false);
        var rows = new List<DeductionRow>();
        foreach (var link in advances.OrderBy(l => l.DocumentDate).ThenBy(l => l.DocumentNumber, StringComparer.Ordinal).ThenBy(l => l.Id))
        {
            var documentId = link.DocumentId;
            var items = (await invoiceItems.ListAsync(i => i.InvoiceId == documentId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Position).ThenBy(i => i.Id).ToList();
            var lines = await vatLines.ListAsync(v => v.LinkId == link.Id, cancellationToken).ConfigureAwait(false);
            foreach (var line in lines.Where(l => l.ResidualNetAmount > 0m).OrderBy(l => l.VatPercentage))
            {
                var rate = DocumentTotalsCalculator.Round(line.VatPercentage);
                var item = items.Find(i => DocumentTotalsCalculator.Round(i.TaxRate) == rate) ?? throw DownPaymentErrors.AdvanceLineMissing(link.DocumentNumber ?? string.Empty);
                rows.Add(new DeductionRow(link.Id, item.Id, link.DocumentNumber ?? string.Empty, link.DocumentDate ?? default, rate, line.ResidualNetAmount, line.ResidualVatAmount, line.ResidualGrossAmount, items.IndexOf(item) + 1));
            }
        }

        return rows;
    }

    /// <summary>
    /// Stores the deduction lines of the issued invoice, takes what they deducted off the advance links, rate by rate, and records the
    /// final invoice in the chain.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="invoice">The final invoice.</param>
    /// <param name="deductions">The rows the invoice deducted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the chain is up to date.</returns>
    public Task RecordAsync(DownPaymentChain chain, Invoice invoice, IReadOnlyList<DeductionRow> deductions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deductions);
        ArgumentNullException.ThrowIfNull(invoice);
        return RecordCoreAsync(chain, invoice, deductions, cancellationToken);
    }

    private async Task RecordCoreAsync(DownPaymentChain chain, Invoice invoice, IReadOnlyList<DeductionRow> deductions, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var finalItems = (await invoiceItems.ListAsync(i => i.InvoiceId == invoice.Id && i.DeductedInvoiceItemId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.DeductedInvoiceItemId!.Value)
            .ToDictionary(group => group.Key, group => group.First());
        var touched = new Dictionary<Guid, (DownPaymentLink Link, IReadOnlyList<DownPaymentLinkVatLine> Lines)>();
        foreach (var row in deductions)
        {
            if (!touched.TryGetValue(row.LinkId, out var pair))
            {
                var link = await links.GetByIdAsync(row.LinkId, cancellationToken).ConfigureAwait(false) ?? throw DownPaymentErrors.LinkNotFound();
                pair = (link, await vatLines.ListAsync(v => v.LinkId == row.LinkId, cancellationToken).ConfigureAwait(false));
                touched[row.LinkId] = pair;
            }

            var deduction = new FinalSettlementDeductionLine(chain.Id, invoice.Id, row.VatRate, row.Net, row.Vat, row.Gross);
            deduction.Reference(row.LinkId, row.AdvanceInvoiceNumber, row.AdvanceInvoiceDate, finalItems.GetValueOrDefault(row.AdvanceItemId)?.Id);
            await deductionLines.AddAsync(deduction, cancellationToken).ConfigureAwait(false);
            pair.Lines.FirstOrDefault(l => DocumentTotalsCalculator.Round(l.VatPercentage) == row.VatRate)?.AddSettled(row.Net, row.Vat, row.Gross);
            pair.Link.AddSettled(row.Gross);
        }

        foreach (var (link, lines) in touched.Values)
        {
            foreach (var line in lines)
            {
                vatLines.Update(line);
            }

            if (lines.Sum(l => l.ResidualGrossAmount) <= 0m)
            {
                link.ChangeStatus(LinkStatuses.Settled);
            }
        }

        var final = new DownPaymentLink(chain.Id, chain.SourceType, chain.SourceId, LinkTypes.FinalSettlementTd01, LinkStatuses.Issued);
        final.SetDocument(invoice.Id, invoice.InvoiceNumber, invoice.Date);
        final.SetAmounts(DocumentTotalsCalculator.Round(invoice.TotalNet), DocumentTotalsCalculator.Round(invoice.TotalTax), DocumentTotalsCalculator.Round(invoice.TotalGross));
        await links.AddAsync(final, cancellationToken).ConfigureAwait(false);
        chain.RecordFinalInvoice(invoice.Id);
    }
}
