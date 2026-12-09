// <copyright file="WithholdingHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services of the withholding settlements: a journal harness for 2026 with a bank account and a payables
/// account that is the default posting account of the payables role, the repositories of the settlements, their lines, the supplier
/// payments, invoices and withholdings, and helpers that add an invoice with its withholding and a payment.
/// </summary>
public sealed class WithholdingHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WithholdingHarness"/> class.
    /// </summary>
    public WithholdingHarness()
    {
        Bank = Ledger.AddAccount("1010");
        Payables = Ledger.AddAccount("2000", type: LedgerAccountTypes.Liability);
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Payables, Payables.Id));
        Calculation = new WithholdingSettlementCalculationService(Settlements, Lines, Payments, Invoices, Withholdings, Journals.Currency, Ledger.ActorService);
        var defaults = new LedgerDefaultAccounts(Journals.PostingAccounts, Ledger.Accounts, new InMemoryRepository<BankAccount>(), Ledger.Tenants, Ledger.TenantProvider.Object, Journals.Currency, Ledger.UnitOfWork.Object);
        Payment = new WithholdingSettlementPaymentService(Ledger.Accounts, defaults, Journals.Posting, Journals.Periods, Ledger.ActorService);
    }

    /// <summary>
    /// Gets the journal harness (fiscal year 2026 with its twelve periods).
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the settlements.
    /// </summary>
    public InMemoryRepository<WithholdingSettlement> Settlements { get; } = new();

    /// <summary>
    /// Gets the settlement lines.
    /// </summary>
    public InMemoryRepository<WithholdingSettlementLine> Lines { get; } = new();

    /// <summary>
    /// Gets the supplier payments.
    /// </summary>
    public InMemoryRepository<SupplierPayment> Payments { get; } = new();

    /// <summary>
    /// Gets the supplier invoices.
    /// </summary>
    public InMemoryRepository<PassiveInvoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the invoice withholdings.
    /// </summary>
    public InMemoryRepository<PassiveInvoiceWithholding> Withholdings { get; } = new();

    /// <summary>
    /// Gets the bank account.
    /// </summary>
    public LedgerAccount Bank { get; }

    /// <summary>
    /// Gets the payables account, the default posting account of the payables role.
    /// </summary>
    public LedgerAccount Payables { get; }

    /// <summary>
    /// Gets the calculation service.
    /// </summary>
    public WithholdingSettlementCalculationService Calculation { get; }

    /// <summary>
    /// Gets the payment service.
    /// </summary>
    public WithholdingSettlementPaymentService Payment { get; }

    /// <summary>
    /// Adds a supplier invoice of 1000 net and 220 VAT that carries a withholding of 200 (20 percent of a taxable amount of 1000).
    /// The amount due is therefore 1020.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="type">The type of the withholding.</param>
    /// <param name="taxable">The taxable amount the withholding states, or <see langword="null"/> when it is not stated.</param>
    /// <param name="rate">The rate of the withholding in percent.</param>
    /// <param name="reason">The reason code of the withholding.</param>
    /// <param name="number">The number of the invoice.</param>
    /// <returns>The invoice.</returns>
    public PassiveInvoice AddInvoice(Guid supplier, string type = "RT01", decimal? taxable = 1000m, decimal rate = 20m, string? reason = "A", string number = "FT-1")
    {
        var invoice = new PassiveInvoice(supplier, number, new DateOnly(2026, 2, 20));
        invoice.SetAmounts(1220m, 1000m, 220m, 0m, 0m, 200m);
        Invoices.Items.Add(invoice);
        var withholding = new PassiveInvoiceWithholding(invoice.Id, supplier, type, rate, 200m);
        withholding.SetDetails(reason, taxable, 2026);
        Withholdings.Items.Add(withholding);
        return invoice;
    }

    /// <summary>
    /// Adds a payment of a supplier invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="amount">The amount paid to the supplier.</param>
    /// <param name="paidAt">The day of the payment.</param>
    /// <param name="type">The type of the payment.</param>
    /// <returns>The payment.</returns>
    public SupplierPayment AddPayment(PassiveInvoice invoice, decimal amount, DateOnly paidAt, string type = SupplierPayment.PaymentType)
    {
        var payment = new SupplierPayment(invoice.Id, amount, paidAt, type);
        Payments.Items.Add(payment);
        return payment;
    }

    /// <summary>
    /// Adds a calculated settlement for a month with one line, and returns it.
    /// </summary>
    /// <param name="month">The month of 2026.</param>
    /// <param name="withheld">The tax withheld of the line.</param>
    /// <param name="f24Code">The F24 tax code of the line, if any.</param>
    /// <returns>The settlement.</returns>
    public WithholdingSettlement AddSettlement(int month = 3, decimal withheld = 200m, string? f24Code = "1040")
    {
        var settlement = new WithholdingSettlement(2026, month, "EUR");
        settlement.ApplyCalculation(withheld, f24Code is null ? 0m : withheld, Ledger.UserId);
        Settlements.Items.Add(settlement);
        Lines.Items.Add(new WithholdingSettlementLine(
            settlement.Id,
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "FT-1",
            new DateOnly(2026, month, 10),
            "RT01",
            new WithholdingLineAmounts("A", f24Code, 1220m, 1000m, 20m, withheld, DetailAssumed: false)));
        return settlement;
    }
}
