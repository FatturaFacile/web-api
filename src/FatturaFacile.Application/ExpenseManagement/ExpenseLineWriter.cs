// <copyright file="ExpenseLineWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Fills an expense line from what the client sent: currency conversion, VAT, card link, receipt and policy assessment.</summary>
/// <param name="receipts">The receipts.</param>
/// <param name="transactions">The card transactions.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="assessor">The line assessor.</param>
public sealed class ExpenseLineWriter(
    IRepository<ExpenseReceipt> receipts,
    IRepository<ExpenseCardTransaction> transactions,
    IRepository<ExpenseLine> lines,
    ExpenseLineAssessor assessor)
{
    private const decimal Percent = 100m;

    /// <summary>Copies the input to the line and assesses it; nothing is saved.</summary>
    /// <param name="report">The report of the line.</param>
    /// <param name="line">The new or existing line.</param>
    /// <param name="input">The fields sent by the client.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(ExpenseReport report, ExpenseLine line, ExpenseLineInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(input);
        return ApplyCoreAsync(report, line, input, cancellationToken);
    }

    private async Task ApplyCoreAsync(ExpenseReport report, ExpenseLine line, ExpenseLineInput input, CancellationToken cancellationToken)
    {
        var category = await assessor.CategoryAsync(input.CategoryId!.Value, cancellationToken).ConfigureAwait(false);
        var currency = input.OriginalCurrency!.Trim().ToUpperInvariant();
        var sameCurrency = string.Equals(currency, report.Currency, StringComparison.Ordinal);
        var rate = sameCurrency ? 1m : input.ExchangeRate ?? throw ExpenseErrors.ExchangeRateRequired();
        var original = ExpenseMoney.Round(input.OriginalAmount!.Value);
        var amount = ExpenseMoney.Round(original * rate);
        var vatRate = input.VatRate ?? 0m;
        var vatOriginal = input.VatAmount ?? (vatRate > 0m ? ExpenseMoney.Round(original * vatRate / (Percent + vatRate)) : 0m);
        var transaction = await CardTransactionAsync(report, line, input, amount, cancellationToken).ConfigureAwait(false);
        var receipt = await ReceiptAsync(input.ReceiptId, cancellationToken).ConfigureAwait(false);
        var merchant = input.MerchantName!.Trim();
        line.ExpenseReportId = report.Id;
        line.ExpenseDate = input.ExpenseDate!.Value;
        line.CategoryId = category.Id;
        line.MerchantName = merchant;
        line.NormalizedMerchant = ExpenseDuplicateDetector.NormalizeMerchant(merchant);
        line.MerchantTaxId = string.IsNullOrWhiteSpace(input.MerchantTaxId) ? null : input.MerchantTaxId.Trim();
        line.Description = string.IsNullOrWhiteSpace(input.Description) ? null : input.Description.Trim();
        line.OriginalAmount = original;
        line.OriginalCurrency = currency;
        line.ExchangeRate = rate;
        line.ExchangeRateDate = sameCurrency ? null : input.ExchangeRateDate;
        line.AmountInBaseCurrency = amount;
        line.VatRate = vatRate;
        line.VatAmount = ExpenseMoney.Round(vatOriginal * rate);
        line.PaymentMethod = transaction is null ? input.PaymentMethod! : ExpensePaymentMethods.CorporateCard;
        line.CorporateCardTransactionId = transaction?.Id;
        line.IsReimbursable = string.Equals(line.PaymentMethod, ExpensePaymentMethods.EmployeeOutOfPocket, StringComparison.Ordinal);
        line.IsTraceablePayment = transaction is not null || (input.IsTraceablePayment ?? true);
        line.ProjectId = input.ProjectId;
        line.BillableToCustomer = input.BillableToCustomer ?? false;
        line.ReceiptId = receipt?.Id;
        line.ReceiptDocumentId = receipt?.DocumentId;
        line.ReceiptSha256 = receipt?.Sha256;
        await assessor.AssessAsync(report, line, category, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpenseCardTransaction?> CardTransactionAsync(ExpenseReport report, ExpenseLine line, ExpenseLineInput input, decimal amount, CancellationToken cancellationToken)
    {
        if (input.CorporateCardTransactionId is not { } id)
        {
            return null;
        }

        var transaction = await transactions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (transaction is null
            || !string.Equals(transaction.Currency, report.Currency, StringComparison.Ordinal)
            || string.Equals(transaction.Status, ExpenseReconciliationStatuses.Ignored, StringComparison.Ordinal)
            || string.Equals(transaction.Status, ExpenseReconciliationStatuses.Disputed, StringComparison.Ordinal))
        {
            throw ExpenseErrors.CardTransactionInvalid();
        }

        var lineId = line.Id;
        var others = (await lines.ListAsync(l => l.CorporateCardTransactionId == id && l.Id != lineId, cancellationToken).ConfigureAwait(false)).Sum(l => l.AmountInBaseCurrency);
        return others + amount > transaction.Amount ? throw ExpenseErrors.CardTransactionExceeded(ExpenseMoney.Text(transaction.Amount)) : transaction;
    }

    private async Task<ExpenseReceipt?> ReceiptAsync(Guid? id, CancellationToken cancellationToken) =>
        id is { } receiptId
            ? await receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.ReceiptInvalid()
            : null;
}
