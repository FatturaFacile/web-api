// <copyright file="FinalSettler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The final settlement invoice of a chain (Laravel "FinalSettlementService"): the whole supply at its own VAT rates, with one negative
/// deduction line per advance invoice and VAT rate for what is still open of it. The taxable of the final invoice is the taxable of the
/// supply less the taxable of the advances, and the same holds for the VAT, so the customer advances close with no suspense balance. The
/// advance invoices are referenced in the XML.
/// </summary>
/// <param name="issuer">The invoice engine.</param>
/// <param name="supply">The supply to bill.</param>
/// <param name="deductions">The advances to deduct.</param>
/// <param name="blockers">What stops a settlement.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="depositService">The deposits.</param>
/// <param name="loader">The loader of the records of a chain.</param>
public sealed class FinalSettler(
    InvoiceIssuer issuer,
    SettlementSupply supply,
    SettlementDeductions deductions,
    SettlementBlockers blockers,
    ChainLedger ledger,
    DepositService depositService,
    ChainLoader loader)
{
    /// <summary>Gets what the final invoice will state, with the references of the XML and the closing entry of the customer advances.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The chain cannot be settled.</exception>
    public Task<FinalSettlementPreviewDto> PreviewAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        return PreviewCoreAsync(chain, cancellationToken);
    }

    /// <summary>
    /// Issues the final settlement invoice and closes the chain. Held earnest money listed in the options is imputed to the price first,
    /// so the advance it becomes is deducted by this very invoice.
    /// </summary>
    /// <param name="chain">The chain.</param>
    /// <param name="options">What the caller stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The final invoice, tracked for insertion.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The chain still has open pro-forma requests or unresolved earnest money.</exception>
    public Task<Invoice> GenerateAsync(DownPaymentChain chain, FinalSettlementOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(options);
        return GenerateCoreAsync(chain, options, cancellationToken);
    }

    private static List<InvoiceLineDraft> ItemsOf(IReadOnlyList<InvoiceLineDraft> lines, IReadOnlyList<DeductionRow> rows)
    {
        var items = new List<InvoiceLineDraft>(lines);
        foreach (var row in rows)
        {
            var rate = row.VatRate.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
            items.Add(new InvoiceLineDraft(
                $"Deduction of advance invoice {row.AdvanceInvoiceNumber} of {row.AdvanceInvoiceDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)} (VAT {rate}%)",
                1m,
                -row.Net,
                row.VatRate)
            {
                DeductedInvoiceItemId = row.AdvanceItemId,
            });
        }

        return items;
    }

    private static void AssertSettleable(DownPaymentChain chain)
    {
        if (chain.FinalInvoiceId is not null)
        {
            throw DownPaymentErrors.ChainAlreadySettled();
        }

        if (string.Equals(chain.Status, ChainStatuses.Cancelled, StringComparison.Ordinal) || string.Equals(chain.Status, ChainStatuses.Forfeited, StringComparison.Ordinal))
        {
            throw DownPaymentErrors.ChainClosed();
        }
    }

    private async Task<FinalSettlementPreviewDto> PreviewCoreAsync(DownPaymentChain chain, CancellationToken cancellationToken)
    {
        AssertSettleable(chain);
        var lines = await supply.LinesAsync(chain, cancellationToken).ConfigureAwait(false);
        var rows = await deductions.ComputeAsync(chain, cancellationToken).ConfigureAwait(false);
        var totals = DocumentTotalsCalculator.Calculate([.. ItemsOf(lines, rows).Select(i => i.ToPricedLine())]);
        var supplyTotals = DocumentTotalsCalculator.Calculate([.. lines.Select(i => i.ToPricedLine())]);
        var deductedNet = DocumentTotalsCalculator.Round(rows.Sum(r => r.Net));
        var deductedVat = DocumentTotalsCalculator.Round(rows.Sum(r => r.Vat));
        var deductedGross = DocumentTotalsCalculator.Round(rows.Sum(r => r.Gross));
        var finalVat = DocumentTotalsCalculator.Round(totals.TotalTax);
        var finalGross = DocumentTotalsCalculator.Round(totals.TotalGross);
        var supplyNet = DocumentTotalsCalculator.Round(supplyTotals.TotalNet);
        List<LinkedDocumentDto> linked = [.. rows.Select((r, index) => new LinkedDocumentDto(r.AdvanceInvoiceNumber, r.AdvanceInvoiceDate, lines.Count + index + 1, r.AdvancePosition))];
        return new FinalSettlementPreviewDto(
            chain.Id,
            chain.Currency,
            [.. lines.Select(l => new SettlementSupplyLineDto(l.Description, l.Quantity, l.UnitPrice, DocumentTotalsCalculator.Round(l.TaxRate)))],
            rows,
            new SettlementTotalsDto(
                supplyNet,
                DocumentTotalsCalculator.Round(supplyTotals.TotalTax),
                DocumentTotalsCalculator.Round(supplyTotals.TotalGross),
                deductedNet,
                deductedVat,
                deductedGross,
                DocumentTotalsCalculator.Round(totals.TotalNet),
                finalVat,
                finalGross,
                DocumentTotalsCalculator.Round(supplyTotals.TotalTax - deductedVat - finalVat)),
            linked,
            [
                new("receivables", finalGross, 0m),
                new("customer_advances", deductedNet, 0m),
                new("sales_revenue", 0m, supplyNet),
                new("output_vat", 0m, finalVat),
            ],
            await blockers.ListAsync(chain, cancellationToken).ConfigureAwait(false));
    }

    private async Task<Invoice> GenerateCoreAsync(DownPaymentChain chain, FinalSettlementOptions options, CancellationToken cancellationToken)
    {
        AssertSettleable(chain);
        var overrides = new BillingOverrides
        {
            Date = new Optional<DateOnly?>(options.Date),
            DueDate = new Optional<DateOnly?>(options.DueDate),
            PaymentMethod = new Optional<string?>(options.PaymentMethod),
        };
        var (date, due) = await issuer.HeaderDatesAsync(overrides, cancellationToken).ConfigureAwait(false);
        foreach (var depositId in options.ImputeDepositIds)
        {
            var deposit = await loader.DepositAsync(chain, depositId, cancellationToken).ConfigureAwait(false);
            _ = await depositService.ResolveAsync(chain, deposit, new DepositResolutionRequest(DepositResolutions.ImputeToPrice, date, Doubled: false, PaymentAccount: null, Notes: null), cancellationToken).ConfigureAwait(false);
        }

        await blockers.AssertNoneAsync(chain, cancellationToken).ConfigureAwait(false);
        var lines = await supply.LinesAsync(chain, cancellationToken).ConfigureAwait(false);
        var rows = await deductions.ComputeAsync(chain, cancellationToken).ConfigureAwait(false);
        await issuer.EnsureRateAsync(chain.Currency, date, cancellationToken).ConfigureAwait(false);
        var quoteId = string.Equals(chain.SourceType, SourceTypes.Quote, StringComparison.Ordinal) ? chain.SourceId : (Guid?)null;
        var invoice = await issuer.IssueAsync(
            chain.CustomerId,
            InvoiceTypes.Standard,
            date,
            chain.Currency,
            created =>
            {
                overrides.Apply(created, due, "Final settlement of the down-payment chain " + chain.ChainNumber);
                created.SetSources(quoteId, chain.SalesOrderId, deliveryNoteId: null, proformaId: null, relatedInvoiceId: null);
                created.SetFiscalFlags(chain.Jurisdiction, splitPayment: false, reverseCharge: false);
            },
            ItemsOf(lines, rows),
            cancellationToken).ConfigureAwait(false);
        await supply.RecordBilledAsync(lines, cancellationToken).ConfigureAwait(false);
        await deductions.RecordAsync(chain, invoice, rows, cancellationToken).ConfigureAwait(false);
        _ = await ledger.RefreshAsync(chain, cancellationToken).ConfigureAwait(false);
        return invoice;
    }
}
