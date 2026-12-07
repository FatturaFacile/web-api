// <copyright file="Pain001World.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// In-memory suppliers, supplier invoices and bank accounts for the pain.001 export tests, with the planner built on them.
/// </summary>
public sealed class Pain001World
{
    /// <summary>
    /// A valid Italian IBAN.
    /// </summary>
    public const string SupplierIban = "IT60X0542811101000000123456";

    /// <summary>
    /// A valid Swiss IBAN.
    /// </summary>
    public const string DebtorIban = "CH9300762011623852957";

    /// <summary>
    /// Initializes a new instance of the <see cref="Pain001World"/> class.
    /// </summary>
    public Pain001World()
    {
        Planner = new Pain001PaymentPlanner(Invoices, Contacts, Accounts);
    }

    /// <summary>
    /// Gets the supplier invoices.
    /// </summary>
    public InMemoryRepository<PassiveInvoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the contacts.
    /// </summary>
    public InMemoryRepository<Contact> Contacts { get; } = new();

    /// <summary>
    /// Gets the bank accounts.
    /// </summary>
    public InMemoryRepository<BankAccount> Accounts { get; } = new();

    /// <summary>
    /// Gets the planner.
    /// </summary>
    public Pain001PaymentPlanner Planner { get; }

    /// <summary>
    /// Adds a supplier.
    /// </summary>
    /// <param name="name">The company name.</param>
    /// <param name="iban">The IBAN, or <see langword="null"/>.</param>
    /// <returns>The supplier.</returns>
    public Contact AddSupplier(string name = "Acme Srl", string? iban = SupplierIban)
    {
        var contact = new Contact(ContactTypes.Supplier, "IT");
        contact.SetLegalProfile(LegalTypes.Company, name, null, null);
        contact.SetBanking(iban, null);
        Contacts.Items.Add(contact);
        return contact;
    }

    /// <summary>
    /// Adds a supplier invoice.
    /// </summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="number">The invoice number.</param>
    /// <param name="total">The total.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="paid">What was paid.</param>
    /// <param name="withholding">The withholding tax.</param>
    /// <param name="split">The split payment VAT.</param>
    /// <returns>The invoice.</returns>
    public PassiveInvoice AddInvoice(Contact supplier, string number = "F-1", decimal total = 122m, string currency = "EUR", decimal paid = 0m, decimal withholding = 0m, decimal split = 0m)
    {
        var invoice = new PassiveInvoice(supplier.Id, number, new DateOnly(2026, 3, 5));
        invoice.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, currency);
        invoice.SetAmounts(total, total, 0m, split, 0m, withholding);
        if (paid > 0m)
        {
            invoice.ApplyPaid(paid);
        }

        Invoices.Items.Add(invoice);
        return invoice;
    }

    /// <summary>
    /// Adds a bank account.
    /// </summary>
    /// <param name="isDefault">Whether it is the default account.</param>
    /// <param name="isActive">Whether it is active.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The account.</returns>
    public BankAccount AddBank(bool isDefault = true, bool isActive = true, string currency = "EUR", string iban = DebtorIban)
    {
        var account = new BankAccount("Test bank", iban);
        account.Configure(currency, glAccountId: null, isDefault, isActive);
        Accounts.Items.Add(account);
        return account;
    }
}
