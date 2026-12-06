// <copyright file="ReceivablesCoreScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A customer with the doubles of the credit management and receivables tests: factories of invoices, payments, limits,
/// ledger entries and settings, all stored in the in memory repositories of the harness.
/// </summary>
public sealed class ReceivablesCoreScenario
{
    public ReceivablesCoreScenario()
    {
        Sales = new SalesOrderHarness();
        Harness = Sales.Receivables;
        Customer = Sales.AddContact("Customer SA").Id;
    }

    public SalesOrderHarness Sales { get; }

    public ReceivablesHarness Harness { get; }

    public Guid Customer { get; }

    /// <summary>
    /// Adds an issued invoice of the customer.
    /// </summary>
    /// <param name="number">The invoice number.</param>
    /// <param name="gross">The gross total.</param>
    /// <param name="due">The due date, or <see langword="null"/> for none.</param>
    /// <param name="paid">What was collected.</param>
    /// <param name="type">The invoice type.</param>
    /// <param name="posted">Whether the invoice is posted rather than approved.</param>
    /// <param name="contact">The customer, or <see langword="null"/> for the one of the scenario.</param>
    /// <returns>The invoice.</returns>
    public Invoice AddInvoice(
        string number = "INV-1",
        decimal gross = 122m,
        DateOnly? due = null,
        decimal paid = 0m,
        string type = InvoiceTypes.Standard,
        bool posted = false,
        Guid? contact = null)
    {
        var invoice = new Invoice(contact ?? Customer, number, type, SalesFixtures.Today.AddDays(-60), "EUR");
        invoice.AssignTenant(Sales.TenantId);
        invoice.SetTotals(gross - 22m, 0m, gross - 22m, 22m, gross);
        invoice.SetDueDate(due);
        if (posted)
        {
            invoice.Issue(SalesFixtures.Now, by: null);
        }
        else
        {
            invoice.Approve();
        }

        if (paid > 0m)
        {
            invoice.ApplyCollected(paid);
        }

        invoice.StampCreated(SalesFixtures.Now, by: null);
        Harness.Invoices.Items.Add(invoice);
        return invoice;
    }

    /// <summary>
    /// Adds a payment recorded on an invoice.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="amount">The amount.</param>
    /// <returns>The payment.</returns>
    public InvoicePayment AddPayment(Invoice invoice, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var payment = new InvoicePayment(invoice.Id, amount, SalesFixtures.Today.AddDays(-5));
        payment.AssignTenant(Sales.TenantId);
        payment.StampCreated(SalesFixtures.Now, by: null);
        Harness.Payments.Items.Add(payment);
        return payment;
    }

    /// <summary>
    /// Adds an open item of the customer.
    /// </summary>
    /// <param name="amount">The original amount.</param>
    /// <param name="due">The due date.</param>
    /// <param name="sequence">The sequence.</param>
    /// <param name="invoice">The invoice, or <see langword="null"/> for none.</param>
    /// <returns>The open item.</returns>
    public ReceivableOpenItem AddItem(decimal amount = 100m, DateOnly? due = null, int sequence = 1, Guid? invoice = null)
    {
        var item = new ReceivableOpenItem(Customer, invoice, sequence);
        item.AssignTenant(Sales.TenantId);
        item.Describe(Customer, ReceivableOpenItem.DocumentInvoice, "INV-" + sequence.ToString(CultureInfo.InvariantCulture), "EUR", amount, SalesFixtures.Today.AddDays(-40), due ?? SalesFixtures.Today.AddDays(10));
        item.StampCreated(SalesFixtures.Now, by: null);
        Harness.Items.Items.Add(item);
        return item;
    }

    /// <summary>
    /// Adds a settlement of an open item.
    /// </summary>
    /// <param name="item">The open item.</param>
    /// <param name="sourceType">The wire type of the source.</param>
    /// <param name="origin">The origin.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="source">The source document, if any.</param>
    /// <returns>The settlement.</returns>
    public ReceivableSettlement AddSettlement(ReceivableOpenItem item, string sourceType, string origin, decimal amount, Guid? source = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        var settlement = new ReceivableSettlement(item.Id, sourceType, origin, amount, SalesFixtures.Today.AddDays(-3));
        settlement.Record(source, "REF", notes: null, allocatedBy: null);
        settlement.AssignTenant(Sales.TenantId);
        settlement.StampCreated(SalesFixtures.Now, by: null);
        Harness.Settlements.Items.Add(settlement);
        return settlement;
    }

    /// <summary>
    /// Adds a payment of the customer that is not tied to an invoice.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <param name="number">The entry number.</param>
    /// <returns>The ledger entry.</returns>
    public CustomerLedgerEntry AddFreePayment(decimal amount, string number = "CLE-FREE-1")
    {
        var entry = new CustomerLedgerEntry(Customer, number, SalesFixtures.Today.AddDays(-2), CustomerLedgerEntry.TypePayment);
        entry.AssignTenant(Sales.TenantId);
        entry.Fill(new CustomerLedgerEntryDetails(null, null, "BANK-" + number, 0m, amount, 0m, "EUR", 1m, Notes: null));
        entry.StampCreated(SalesFixtures.Now, by: null);
        Harness.Ledger.Items.Add(entry);
        return entry;
    }

    /// <summary>
    /// Adds a credit limit of the customer.
    /// </summary>
    /// <param name="granted">The granted limit.</param>
    /// <param name="reaction">The reaction to a breach.</param>
    /// <param name="insured">The insured limit.</param>
    /// <param name="maxOverdueDays">The tolerated overdue days, or <see langword="null"/> for none.</param>
    /// <param name="validFrom">The first day of validity.</param>
    /// <param name="validTo">The last day of validity.</param>
    /// <param name="active">Whether the limit is active.</param>
    /// <returns>The limit.</returns>
    public CreditLimit AddLimit(
        decimal granted,
        CreditReactionPolicy reaction = CreditReactionPolicy.BlockOrder,
        decimal insured = 0m,
        int? maxOverdueDays = null,
        DateOnly? validFrom = null,
        DateOnly? validTo = null,
        bool active = true)
    {
        var from = validFrom ?? SalesFixtures.Today.AddDays(-100);
        var limit = new CreditLimit(Customer, "EUR", granted, from);
        limit.Apply(new CreditLimitTerms("EUR", granted, insured, InsurerName: null, PolicyNumber: null, 100m, maxOverdueDays, 0m, reaction, from, validTo, active, Notes: null));
        limit.AssignTenant(Sales.TenantId);
        limit.StampCreated(SalesFixtures.Now, by: null);
        Harness.Limits.Items.Add(limit);
        return limit;
    }

    /// <summary>
    /// Adds an override of the credit check of the customer.
    /// </summary>
    /// <param name="scope">The scope (order, delivery_note or all).</param>
    /// <param name="expires">When the override expires, or <see langword="null"/> for never.</param>
    /// <returns>The override.</returns>
    public CustomerCreditOverride AddOverride(string scope = "all", DateTime? expires = null)
    {
        var creditOverride = new CustomerCreditOverride(Customer, scope, "Key account", Harness.UserId);
        creditOverride.AssignTenant(Sales.TenantId);
        creditOverride.StampCreated(SalesFixtures.Now, by: null);
        if (expires is { } at)
        {
            creditOverride.ExpireAt(at);
        }

        Harness.Overrides.Items.Add(creditOverride);
        return creditOverride;
    }

    /// <summary>
    /// Stores a preference of the sales group in the tenant.
    /// </summary>
    /// <param name="json">The JSON object of the values.</param>
    public void SetSalesPreferences(string json)
    {
        var values = JsonElement.Parse(json).Deserialize<Dictionary<string, JsonElement>>() ?? [];
        _ = Harness.Tenant.UpdatePreferences("sales", values);
    }

    /// <summary>
    /// Adds a confirmed order of the customer with one line.
    /// </summary>
    /// <param name="status">The order status.</param>
    /// <param name="unitPrice">The net price of the line.</param>
    /// <param name="number">The order number.</param>
    /// <returns>The order.</returns>
    public SalesOrder AddOrder(string status = SalesOrderStatus.Confirmed, decimal unitPrice = 100m, string number = "SO-1")
    {
        var order = Sales.AddOrder(number, status, Customer);
        _ = Sales.AddItem(order, unitPrice: unitPrice);
        order.SetTotals(unitPrice, 0m, unitPrice, unitPrice * 0.22m, unitPrice * 1.22m);
        return order;
    }
}
