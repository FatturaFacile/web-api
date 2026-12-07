// <copyright file="Us1099Harness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Us1099;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services of the US 1099 data: a ledger harness, in-memory recipients, payments, supplier payments and
/// supplier invoices, a secret protector that wraps the text in "enc(...)", and the summary service.
/// </summary>
public sealed class Us1099Harness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Us1099Harness"/> class.
    /// </summary>
    public Us1099Harness()
    {
        _ = Protector.Setup(p => p.Protect(It.IsAny<string>())).Returns((string text) => "enc(" + text + ")");
        Summaries = new Us1099SummaryService(Recipients, Payments);
    }

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger { get; } = new();

    /// <summary>
    /// Gets the accounting access check.
    /// </summary>
    public LedgerAccountingAccess Access => Ledger.Access;

    /// <summary>
    /// Gets the recipients.
    /// </summary>
    public InMemoryRepository<Us1099Recipient> Recipients { get; } = new();

    /// <summary>
    /// Gets the 1099 payments.
    /// </summary>
    public InMemoryRepository<Us1099Payment> Payments { get; } = new();

    /// <summary>
    /// Gets the supplier payments.
    /// </summary>
    public InMemoryRepository<SupplierPayment> SupplierPayments { get; } = new();

    /// <summary>
    /// Gets the supplier invoices.
    /// </summary>
    public InMemoryRepository<PassiveInvoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the secret protector double.
    /// </summary>
    public Mock<ISecretProtector> Protector { get; } = new();

    /// <summary>
    /// Gets the summary service.
    /// </summary>
    public Us1099SummaryService Summaries { get; }

    /// <summary>
    /// Gives the signed-in member an accounting role.
    /// </summary>
    public void GrantAccounting() => _ = Ledger.AddMembership(TenantRoles.Accountant);

    /// <summary>
    /// Gives the signed-in member a role without accounting access.
    /// </summary>
    public void GrantReadOnly() => _ = Ledger.AddMembership(TenantRoles.AccountantReadonly);

    /// <summary>
    /// Adds a recipient.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="exempt">Whether the recipient is exempt.</param>
    /// <param name="tin">The taxpayer identification number, or <see langword="null"/>.</param>
    /// <returns>The recipient.</returns>
    public Us1099Recipient AddRecipient(string name = "Acme", bool exempt = false, string? tin = "12-3456789")
    {
        var recipient = new Us1099Recipient(name);
        recipient.Revise(name, businessName: null, Us1099Vocabulary.TinEin, Us1099Vocabulary.FormNec, exempt, w9ReceivedOn: null);
        if (tin is not null)
        {
            recipient.SetTin(tin, text => "enc(" + text + ")");
        }

        Recipients.Items.Add(recipient);
        return recipient;
    }

    /// <summary>
    /// Adds a 1099 payment.
    /// </summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="paidOn">The day of the payment ("Y-m-d").</param>
    /// <param name="amount">The amount.</param>
    /// <param name="form">The form.</param>
    /// <param name="box">The box.</param>
    /// <param name="supplierPaymentId">The supplier payment, if any.</param>
    /// <returns>The payment.</returns>
    public Us1099Payment AddPayment(Us1099Recipient recipient, string paidOn = "2026-03-10", decimal amount = 100m, string form = Us1099Vocabulary.FormNec, string box = "1", Guid? supplierPaymentId = null)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        var payment = new Us1099Payment(recipient.Id, supplierPaymentId, DateOnly.Parse(paidOn, CultureInfo.InvariantCulture), amount, form, box);
        Payments.Items.Add(payment);
        return payment;
    }

    /// <summary>
    /// Adds a supplier invoice.
    /// </summary>
    /// <param name="number">The invoice number.</param>
    /// <returns>The invoice.</returns>
    public PassiveInvoice AddInvoice(string number = "FT-1")
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), number, new DateOnly(2026, 2, 20));
        Invoices.Items.Add(invoice);
        return invoice;
    }

    /// <summary>
    /// Adds a supplier payment.
    /// </summary>
    /// <param name="invoice">The invoice it pays; a fresh invoice is added when it is <see langword="null"/>.</param>
    /// <param name="paidAt">The day of the payment ("Y-m-d").</param>
    /// <param name="amount">The amount.</param>
    /// <param name="type">The type of the payment.</param>
    /// <param name="currency">The currency, or <see langword="null"/>.</param>
    /// <returns>The supplier payment.</returns>
    public SupplierPayment AddSupplierPayment(PassiveInvoice? invoice = null, string paidAt = "2026-03-10", decimal amount = 250m, string type = SupplierPayment.PaymentType, string? currency = "USD")
    {
        var payment = new SupplierPayment((invoice ?? AddInvoice()).Id, amount, DateOnly.Parse(paidAt, CultureInfo.InvariantCulture), type);
        payment.SetDetails(currency, "REF-1", notes: null);
        SupplierPayments.Items.Add(payment);
        return payment;
    }
}
