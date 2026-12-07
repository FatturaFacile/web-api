// <copyright file="PaymentImportsHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Sales.PaymentImports;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The doubles and the real services the bank statement import tests need, on top of the invoice harness.
/// </summary>
public sealed class PaymentImportsHarness
{
    public PaymentImportsHarness()
    {
        Matcher = new PaymentImportMatcher(Invoices.Invoices);
        Booker = new PaymentImportBooker(Invoices.Invoices, Invoices.Payments, Invoices.Sales.Events.Object, Invoices.Sales.Calendar.Object, BankAccounts.Object, Invoices.PaymentJournal.Object);
        Assembler = new PaymentImportAssembler(Lines, TestMapper.Create());
    }

    public InvoiceHarness Invoices { get; } = new();

    public Mock<IBankLedgerAccountResolver> BankAccounts { get; } = new();

    public InMemoryRepository<PaymentImport> Imports { get; } = new();

    public InMemoryRepository<PaymentImportLine> Lines { get; } = new();

    public PaymentImportMatcher Matcher { get; }

    public PaymentImportBooker Booker { get; }

    public PaymentImportAssembler Assembler { get; }

    public static string Statement(string remittance, string amount = "122", string reference = "ref-1", string extra = "") =>
        "<Document><BkToCstmrStmt><Stmt><Ntry><Amt Ccy=\"EUR\">" + amount + "</Amt><CdtDbtInd>CRDT</CdtDbtInd>"
        + "<BookgDt><Dt>2026-06-10</Dt></BookgDt>" + extra
        + "<NtryDtls><TxDtls><Refs><AcctSvcrRef>" + reference + "</AcctSvcrRef></Refs>"
        + "<RmtInf><Ustrd>" + remittance + "</Ustrd></RmtInf></TxDtls></NtryDtls></Ntry></Stmt></BkToCstmrStmt></Document>";

    public static PaymentImportLine NewLine(decimal amount = 122m, string currency = "EUR", decimal fee = 0m, DateOnly? booked = null, string? reference = null)
    {
        var line = new PaymentImportLine(Guid.NewGuid(), "hash-" + Guid.NewGuid().ToString("N"), amount, currency);
        line.SetDetails(booked, reference, "Pay it", "Acme", fee, null);
        return line;
    }

    public ImportPaymentsCommandHandler ImportHandler() =>
        new(Imports, Lines, Matcher, Booker, Invoices.CurrentUser.Object, Assembler, Invoices.Sales.UnitOfWork.Object);

    public MatchPaymentImportLineCommandHandler MatchHandler() =>
        new(Imports, Lines, Invoices.Invoices, Booker, Assembler, Invoices.Sales.UnitOfWork.Object);
}
