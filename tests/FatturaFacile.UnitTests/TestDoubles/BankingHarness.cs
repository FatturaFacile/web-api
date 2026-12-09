// <copyright file="BankingHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services the bank statement tests need: in-memory repositories, a real ledger (accounts, periods and
/// posting) and the real posters of the receipts and of the supplier payments.
/// </summary>
public sealed class BankingHarness
{
    public static readonly DateOnly BookingDate = new(2026, 7, 5);

    public BankingHarness()
    {
        Calendar.Setup(c => c.TodayAsync(It.IsAny<CancellationToken>())).ReturnsAsync(BookingDate);
        Tenants.SetupGet(t => t.TenantId).Returns(Guid.NewGuid());
        Receivables = Posting.AddRole(PostingAccountRoles.Receivables, "1200");
        Payables = Posting.AddRole(PostingAccountRoles.Payables, "2100", LedgerAccountTypes.Liability);
        Bank = Posting.Ledger.AddAccount("1010");
        Fees = Posting.Ledger.AddAccount("6570", type: LedgerAccountTypes.Expense);
        Repositories = new BankingRepositories(Statements, Lines, Rules, Invoices, InvoicePayments, PassiveInvoices, SupplierPayments);
        Resolver = new BankLedgerAccountResolver(Accounts);
        Recorder = new SupplierPaymentRecorder(SupplierPayments, Tenants.Object);
        SupplierJournal = new SupplierPaymentJournalPoster(Posting.Poster, Posting.DefaultAccounts, Posting.Exchange, PassiveInvoices);
        InvoiceJournal = new InvoicePaymentJournalPoster(Posting.Poster, Posting.DefaultAccounts, Posting.Exchange);
        Booker = new BankLinePaymentBooker(Repositories, Recorder, InvoiceJournal, SupplierJournal, Posting.Poster, Events.Object, Calendar.Object);
        Categories = new BankLineCategoryPoster(Posting.Ledger.Accounts, Posting.Poster);
        Matcher = new BankLineMatcher(Invoices, PassiveInvoices);
        Reconciler = new BankLineReconciler(Repositories, Matcher, Booker, Categories, Resolver, Calendar.Object);
        UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        Importer = new BankStatementImporter(Statements, Lines, Resolver, Reconciler, UnitOfWork.Object);
        Assembler = new BankStatementAssembler(Lines, TestMapper.Create());
    }

    public PostingHarness Posting { get; } = new();

    public InMemoryRepository<BankAccount> Accounts { get; } = new();

    public InMemoryRepository<BankStatement> Statements { get; } = new();

    public InMemoryRepository<BankStatementLine> Lines { get; } = new();

    public InMemoryRepository<BankReconciliationRule> Rules { get; } = new();

    public InMemoryRepository<Invoice> Invoices { get; } = new();

    public InMemoryRepository<InvoicePayment> InvoicePayments { get; } = new();

    public InMemoryRepository<PassiveInvoice> PassiveInvoices { get; } = new();

    public InMemoryRepository<SupplierPayment> SupplierPayments { get; } = new();

    public Mock<IDocumentEventRecorder> Events { get; } = new();

    public Mock<ITenantCalendar> Calendar { get; } = new();

    public Mock<ITenantProvider> Tenants { get; } = new();

    public Mock<IUnitOfWork> UnitOfWork { get; } = new();

    public LedgerAccount Receivables { get; }

    public LedgerAccount Payables { get; }

    public LedgerAccount Bank { get; }

    public LedgerAccount Fees { get; }

    public BankingRepositories Repositories { get; }

    public BankLedgerAccountResolver Resolver { get; }

    public SupplierPaymentRecorder Recorder { get; }

    public SupplierPaymentJournalPoster SupplierJournal { get; }

    public InvoicePaymentJournalPoster InvoiceJournal { get; }

    public BankLinePaymentBooker Booker { get; }

    public BankLineCategoryPoster Categories { get; }

    public BankLineMatcher Matcher { get; }

    public BankLineReconciler Reconciler { get; }

    public BankStatementImporter Importer { get; }

    public BankStatementAssembler Assembler { get; }

    public static string Camt(string iban, params string[] entries) =>
        "<Document><BkToCstmrStmt><Stmt><Acct><Id><IBAN>" + iban + "</IBAN></Id><Ccy>EUR</Ccy></Acct>"
        + "<Bal><Tp><CdOrPrtry><Cd>OPBD</Cd></CdOrPrtry></Tp><Amt Ccy=\"EUR\">100.00</Amt><CdtDbtInd>CRDT</CdtDbtInd></Bal>"
        + "<Bal><Tp><CdOrPrtry><Cd>CLBD</Cd></CdOrPrtry></Tp><Amt Ccy=\"EUR\">150.00</Amt><CdtDbtInd>CRDT</CdtDbtInd><Dt><Dt>2026-07-05</Dt></Dt></Bal>"
        + string.Concat(entries) + "</Stmt></BkToCstmrStmt></Document>";

    public static string Entry(string indicator, string amount, string remittance, string reference = "REF-1") =>
        "<Ntry><Amt Ccy=\"EUR\">" + amount + "</Amt><CdtDbtInd>" + indicator + "</CdtDbtInd><BookgDt><Dt>2026-07-05</Dt></BookgDt>"
        + "<NtryDtls><TxDtls><Refs><AcctSvcrRef>" + reference + "</AcctSvcrRef></Refs>"
        + "<RmtInf><Ustrd>" + remittance + "</Ustrd></RmtInf></TxDtls></NtryDtls></Ntry>";

    public static BankRuleDefinition Definition(string name = "Bank fees", string category = BankingVocabulary.BankFee) =>
        new() { Name = name, Category = category };

    public BankAccount AddBank(string iban = "CH9300762011623852957", bool linked = true, bool isDefault = true, bool isActive = true)
    {
        var account = new BankAccount("Test bank", iban);
        account.Configure("EUR", linked ? Bank.Id : null, isDefault, isActive);
        Accounts.Items.Add(account);
        return account;
    }

    public BankStatement AddStatement(Guid? bankAccountId = null)
    {
        var statement = new BankStatement(BankingVocabulary.Camt053, "CH9300762011623852957", BookingDate, "EUR");
        statement.SetSource("a".PadRight(BankStatement.HashLength, 'a'), bankAccountId);
        Statements.Items.Add(statement);
        return statement;
    }

    public BankStatementLine AddLine(
        BankStatement statement,
        string direction = BankingVocabulary.Credit,
        decimal amount = 60m,
        string? description = null,
        string currency = "EUR",
        string? reference = null,
        string? counterpart = null)
    {
        var number = Lines.Items.Count(l => l.BankStatementId == statement.Id) + 1;
        var line = new BankStatementLine(statement.Id, number, BookingDate, direction, amount, currency, Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N"));
        line.SetDetails(reference, qrReference: null, description, counterpart, counterpartIban: null, entryReference: "BANK-1", feeAmount: 0m);
        Lines.Items.Add(line);
        statement.SetTotals(Lines.Items.Count(l => l.BankStatementId == statement.Id), 0, 0m, 0m);
        return line;
    }

    public Invoice AddInvoice(string number = "INV-1", decimal gross = 60m, string currency = "EUR", string type = InvoiceTypes.Standard)
    {
        var invoice = new Invoice(Guid.NewGuid(), number, type, BookingDate, currency);
        invoice.SetTotals(gross, 0m, gross, 0m, gross);
        invoice.LinkJournalEntry(Guid.NewGuid());
        Invoices.Items.Add(invoice);
        return invoice;
    }

    public PassiveInvoice AddPassive(string number = "F-77", decimal total = 122m, string documentType = PassiveInvoiceStatuses.InvoiceDocumentType)
    {
        var invoice = new PassiveInvoice(Guid.NewGuid(), number, BookingDate);
        invoice.SetKind(documentType, "EUR");
        invoice.SetAmounts(total, total, 0m, 0m, 0m, 0m);
        invoice.LinkJournalEntry(Guid.NewGuid());
        PassiveInvoices.Items.Add(invoice);
        return invoice;
    }

    public BankReconciliationRule AddRule(BankRuleDefinition? definition = null)
    {
        var rule = new BankReconciliationRule(definition ?? Definition());
        Rules.Items.Add(rule);
        return rule;
    }
}
