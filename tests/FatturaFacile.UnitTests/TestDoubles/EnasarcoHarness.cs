// <copyright file="EnasarcoHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services of the ENASARCO statements: a journal harness for 2026, in-memory parameters, statements,
/// supplier invoices and withholdings, the commission reader and the statement service.
/// </summary>
public sealed class EnasarcoHarness
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EnasarcoHarness"/> class.
    /// </summary>
    public EnasarcoHarness()
    {
        Expense = Ledger.AddAccount("6000", type: LedgerAccountTypes.Expense);
        Payables = Ledger.AddAccount("2000", type: LedgerAccountTypes.Liability);
        Reader = new EnasarcoCommissionReader(Withholdings, Invoices);
        Service = new EnasarcoPrincipalStatementService(Parameters, Statements, Reader, Journals.PostingAccounts, Journals.Posting, Journals.Periods, Journals.Currency, Ledger.ActorService);
    }

    /// <summary>
    /// Gets the journal harness (fiscal year 2026).
    /// </summary>
    public JournalHarness Journals { get; } = new();

    /// <summary>
    /// Gets the general ledger harness.
    /// </summary>
    public LedgerHarness Ledger => Journals.Ledger;

    /// <summary>
    /// Gets the parameters.
    /// </summary>
    public InMemoryRepository<EnasarcoParameter> Parameters { get; } = new();

    /// <summary>
    /// Gets the statements.
    /// </summary>
    public InMemoryRepository<EnasarcoPrincipalStatement> Statements { get; } = new();

    /// <summary>
    /// Gets the supplier invoices.
    /// </summary>
    public InMemoryRepository<PassiveInvoice> Invoices { get; } = new();

    /// <summary>
    /// Gets the invoice withholdings.
    /// </summary>
    public InMemoryRepository<PassiveInvoiceWithholding> Withholdings { get; } = new();

    /// <summary>
    /// Gets the purchase expense account.
    /// </summary>
    public LedgerAccount Expense { get; }

    /// <summary>
    /// Gets the payables account.
    /// </summary>
    public LedgerAccount Payables { get; }

    /// <summary>
    /// Gets the commission reader.
    /// </summary>
    public EnasarcoCommissionReader Reader { get; }

    /// <summary>
    /// Gets the statement service.
    /// </summary>
    public EnasarcoPrincipalStatementService Service { get; }

    /// <summary>
    /// Points the purchase expense and payables roles at the accounts of the harness.
    /// </summary>
    public void ConfigurePostingAccounts()
    {
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.PurchaseExpense, Expense.Id));
        Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.Payables, Payables.Id));
    }

    /// <summary>
    /// Adds parameters to the repository.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="agentType">The agent type.</param>
    /// <param name="rate">The contribution rate in percent.</param>
    /// <param name="share">The agent share in percent.</param>
    /// <param name="ceiling">The annual ceiling.</param>
    /// <returns>The parameters.</returns>
    public EnasarcoParameter AddParameter(int year = 2026, string agentType = "single_mandate", decimal rate = 10m, decimal share = 50m, decimal ceiling = 1000m)
    {
        var parameter = new EnasarcoParameter(year, agentType);
        parameter.Apply(rate, share, ceiling, 0m, "Test circular");
        Parameters.Items.Add(parameter);
        return parameter;
    }

    /// <summary>
    /// Adds a supplier invoice that carries a withholding.
    /// </summary>
    /// <param name="supplier">The supplier (the agent).</param>
    /// <param name="date">The invoice date.</param>
    /// <param name="net">The net amount.</param>
    /// <param name="type">The withholding type.</param>
    /// <param name="creditNote">Whether the document is a credit note.</param>
    /// <returns>The invoice.</returns>
    public PassiveInvoice AddInvoice(Guid supplier, DateOnly date, decimal net, string type = "RT04", bool creditNote = false)
    {
        var invoice = new PassiveInvoice(supplier, "INV-" + (Invoices.Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), date);
        invoice.SetKind(creditNote ? PassiveInvoiceStatuses.CreditNoteDocumentType : PassiveInvoiceStatuses.InvoiceDocumentType, "EUR");
        invoice.SetAmounts(net, net, 0m, 0m, 0m, 0m);
        Invoices.Items.Add(invoice);
        Withholdings.Items.Add(new PassiveInvoiceWithholding(invoice.Id, supplier, type, 10m, net / 10m));
        return invoice;
    }

    /// <summary>
    /// Adds a statement to the repository.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="quarter">The quarter.</param>
    /// <param name="contact">The agent.</param>
    /// <param name="subjectBase">The commissions subject to the contribution.</param>
    /// <param name="agentType">The agent type.</param>
    /// <returns>The statement.</returns>
    public EnasarcoPrincipalStatement AddStatement(int year, int quarter, Guid contact, decimal subjectBase, string agentType = "single_mandate")
    {
        var parameter = new EnasarcoParameter(year, agentType);
        parameter.Apply(10m, 50m, 1000m, 0m, "Test circular");
        var statement = new EnasarcoPrincipalStatement(year, quarter, contact, agentType);
        statement.Apply(1, subjectBase, parameter, EnasarcoContribution.Calculate(subjectBase, 0m, parameter), 0m);
        Statements.Items.Add(statement);
        return statement;
    }
}
