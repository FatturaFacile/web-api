// <copyright file="DepositImputation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Imputes a held deposit to the price of its order (Laravel "DepositService::imputeToPrice"): the deposit becomes a VAT-bearing advance
/// invoice at the rates of the order, settled with the deposit; the liability moves to the customer advances and the VAT of the advance
/// is due from the day of the imputation.
/// </summary>
/// <param name="advances">The emission of the advance invoice.</param>
/// <param name="journal">The ledger entries of the deposits.</param>
/// <param name="ledger">The analytical ledger of the chain.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="payments">The payments of the invoices.</param>
/// <param name="installments">The installments.</param>
public sealed class DepositImputation(
    AdvanceEmitter advances,
    DepositJournal journal,
    ChainLedger ledger,
    IRepository<Invoice> invoices,
    IRepository<InvoicePayment> payments,
    IRepository<DownPaymentInstallment> installments)
{
    /// <summary>Gets the advance a deposit would become, split over the VAT rates still open of the chain.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="amount">The amount of the deposit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The advance.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The deposit does not fit in what is left of the order.</exception>
    public Task<AdvanceRow> PlanAsync(DownPaymentChain chain, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        return PlanCoreAsync(chain, amount, cancellationToken);
    }

    /// <summary>Imputes the deposit to the price.</summary>
    /// <param name="chain">The chain.</param>
    /// <param name="deposit">The deposit.</param>
    /// <param name="date">The day of the imputation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the deposit is released.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The deposit does not split exactly over the VAT rates of the order.</exception>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The advance invoice cannot be read back.</exception>
    public Task ImputeAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(chain);
        ArgumentNullException.ThrowIfNull(deposit);
        return ImputeCoreAsync(chain, deposit, date, cancellationToken);
    }

    private async Task ImputeCoreAsync(DownPaymentChain chain, EarnestAndSecurityDeposit deposit, DateOnly date, CancellationToken cancellationToken)
    {
        var row = await PlanAsync(chain, deposit.Amount, cancellationToken).ConfigureAwait(false);
        if (row.AmountGross != deposit.Amount)
        {
            throw DownPaymentErrors.DepositVatSplitNotExact(deposit.Amount, row.AmountGross);
        }

        var installment = deposit.InstallmentId is { } installmentId
            ? (await installments.ListAsync(i => i.Id == installmentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            : null;
        var label = $"Deposit {deposit.ReceiptNumber} imputed to the price";
        var advance = await advances.IssueAdvanceAsync(chain, installment: null, row.VatBreakdown, new AdvanceOptions(date, date, label), proforma: null, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(advance.DocumentId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), advance.DocumentId.Value);

        // The advance invoice is settled by the deposit, not by a bank movement.
        var payment = new InvoicePayment(invoice.Id, deposit.Amount, date);
        payment.AssignTenant(invoice.TenantId);
        payment.SetDetails(paymentMethod: null, "DEP-" + deposit.Id.ToString("D", System.Globalization.CultureInfo.InvariantCulture), $"Deposit {deposit.ReceiptNumber} imputed to the price");
        await payments.AddAsync(payment, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(DocumentTotalsCalculator.Round(deposit.Amount));
        invoices.Update(invoice);

        var entry = await journal.ImputeAsync(chain, deposit, date, invoice, cancellationToken).ConfigureAwait(false);
        payment.LinkJournalEntry(entry);
        deposit.Release(DepositStatuses.ConvertedToAdvance, entry, 0m, advance.DocumentId);
        installment?.Link(InstallmentStatuses.Converted, documentId: null, advance.DocumentId);
    }

    private async Task<AdvanceRow> PlanCoreAsync(DownPaymentChain chain, decimal amount, CancellationToken cancellationToken)
    {
        var open = await ledger.ResidualBasesAsync(chain, cancellationToken).ConfigureAwait(false);
        return InstallmentPlanner.ComputeAdvance(CalculationModes.FixedGross, percentage: null, amount, chain.TotalContractNet, open);
    }
}
