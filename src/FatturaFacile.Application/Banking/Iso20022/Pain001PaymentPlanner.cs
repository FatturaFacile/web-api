// <copyright file="Pain001PaymentPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Iso20022;

/// <summary>
/// Plans the credit transfers of a pain.001 export: every supplier invoice becomes one transfer of the amount still to be paid to
/// the supplier (total, less what was paid, the withholding tax and the split payment VAT) to the IBAN on the supplier contact,
/// debiting the requested bank account or, failing that, the default (or only) active one.
/// </summary>
/// <param name="invoices">The supplier invoice repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="accounts">The bank account repository.</param>
public sealed class Pain001PaymentPlanner(IRepository<PassiveInvoice> invoices, IRepository<Contact> contacts, IRepository<BankAccount> accounts)
{
    /// <summary>
    /// The problem code of an invoice with nothing left to pay.
    /// </summary>
    public const string InvoiceNotPayableCode = "invoice_not_payable";

    /// <summary>
    /// The problem code of a supplier without a valid IBAN.
    /// </summary>
    public const string SupplierIbanMissingCode = "supplier_iban_missing";

    /// <summary>
    /// The problem code of invoices in different currencies.
    /// </summary>
    public const string MixedCurrenciesCode = "mixed_currencies";

    /// <summary>
    /// The problem code of an export without a bank account to debit.
    /// </summary>
    public const string DebtorAccountMissingCode = "debtor_account_missing";

    /// <summary>
    /// The problem code of a bank account in another currency than the invoices.
    /// </summary>
    public const string DebtorCurrencyMismatchCode = "debtor_currency_mismatch";

    /// <summary>
    /// Gets the amount still to be paid to the supplier of an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The amount (never negative).</returns>
    public static decimal PayableOf(PassiveInvoice invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return Math.Max(0m, invoice.TotalAmount - invoice.TotalPaid - invoice.WithholdingTaxAmount - invoice.SplitPaymentTaxAmount);
    }

    /// <summary>
    /// Plans the export.
    /// </summary>
    /// <param name="invoiceIds">The invoices to pay (valid ids of existing invoices).</param>
    /// <param name="bankAccountId">The account to debit, or <see langword="null"/> for the default one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="BusinessRuleViolationException">An invoice cannot be paid or no account can be debited.</exception>
    public Task<Pain001Plan> PlanAsync(IReadOnlyList<Guid> invoiceIds, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoiceIds);
        return PlanCoreAsync(invoiceIds, bankAccountId, cancellationToken);
    }

    private static string EndToEndOf(PassiveInvoice invoice)
    {
        var cleaned = new string([.. invoice.InvoiceNumber.Select(static c => char.IsAsciiLetterOrDigit(c) ? c : '-')]).Trim('-');
        return cleaned.Length > 0 ? cleaned : invoice.Id.ToString("N");
    }

    private async Task<Pain001Plan> PlanCoreAsync(IReadOnlyList<Guid> invoiceIds, Guid? bankAccountId, CancellationToken cancellationToken)
    {
        var found = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(static i => i.Id);
        var ordered = invoiceIds.Select(id => found[id]).ToList();
        var currencies = ordered.Select(static i => i.Currency).Distinct(StringComparer.Ordinal).ToList();
        if (currencies.Count > 1)
        {
            throw new BusinessRuleViolationException(MixedCurrenciesCode, "The invoices are in different currencies; export them separately.");
        }

        var supplierIds = ordered.Select(static i => i.SupplierId).Distinct().ToList();
        var suppliers = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(static c => c.Id);
        var payments = new List<Pain001Payment>(ordered.Count);
        foreach (var invoice in ordered)
        {
            var amount = PayableOf(invoice);
            if (amount <= 0m)
            {
                throw new BusinessRuleViolationException(InvoiceNotPayableCode, $"Invoice {invoice.InvoiceNumber} has nothing left to pay.");
            }

            var supplier = suppliers[invoice.SupplierId];
            var iban = IbanChecks.Normalize(supplier.Iban);
            if (!IbanChecks.IsChecksumValid(iban))
            {
                throw new BusinessRuleViolationException(SupplierIbanMissingCode, $"The supplier of invoice {invoice.InvoiceNumber} has no valid IBAN.");
            }

            var remittance = string.Create(CultureInfo.InvariantCulture, $"Invoice {invoice.InvoiceNumber} of {invoice.Date:yyyy-MM-dd}");
            payments.Add(new Pain001Payment(EndToEndOf(invoice), supplier.DisplayName, iban, amount, remittance));
        }

        var debtor = await FindDebtorAsync(bankAccountId, cancellationToken).ConfigureAwait(false);
        var currency = currencies[0];
        return string.Equals(debtor.Currency, currency, StringComparison.Ordinal)
            ? new Pain001Plan(debtor, currency, payments)
            : throw new BusinessRuleViolationException(DebtorCurrencyMismatchCode, $"The bank account is in {debtor.Currency} but the invoices are in {currency}.");
    }

    private async Task<BankAccount> FindDebtorAsync(Guid? bankAccountId, CancellationToken cancellationToken)
    {
        var chosen = bankAccountId is { } id
            ? (await accounts.ListAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            : await FindDefaultAsync(cancellationToken).ConfigureAwait(false);
        return chosen ?? throw new BusinessRuleViolationException(DebtorAccountMissingCode, "There is no bank account to debit; pass a bank_account_id.");
    }

    private async Task<BankAccount?> FindDefaultAsync(CancellationToken cancellationToken)
    {
        var active = await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        var chosen = active.FirstOrDefault(static a => a.IsDefault);
        return chosen is null && active.Count == 1 ? active[0] : chosen;
    }
}
