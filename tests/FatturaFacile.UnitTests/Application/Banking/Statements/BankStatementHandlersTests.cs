// <copyright file="BankStatementHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankStatementHandlersTests
{
    private readonly BankingHarness _harness = new();
    private readonly Mock<IAcademyErpEventPublisher> _academy = new();
    private readonly ReconciliationLinePager _pager = new(new FakeQueryExecutor(), TestMapper.Create());

    [Fact]
    public async Task ListStatements_FiltersAndSortsNewestFirst()
    {
        var older = _harness.AddStatement();
        var newer = new BankStatement(BankingVocabulary.Camt054, "CH9300762011623852957", BankingHarness.BookingDate.AddDays(3), "EUR");
        _harness.Statements.Items.Add(newer);
        var handler = new ListBankStatementsQueryHandler(_harness.Statements, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

        var all = await handler.Handle(new ListBankStatementsQuery(GridRequest.Default), CancellationToken.None);
        var filtered = await handler.Handle(new ListBankStatementsQuery(GridRequest.Default, "draft", "camt053", "ch93 0076 2011 6238 5295 7"), CancellationToken.None);

        Assert.Equal([newer.Id, older.Id], all.Page!.Items.Select(s => s.Id));
        Assert.Equal(older.Id, Assert.Single(filtered.Page!.Items).Id);
    }

    [Fact]
    public async Task ListStatements_RejectsNull() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListBankStatementsQueryHandler(_harness.Statements, new GridQuery(new FakeQueryExecutor()), TestMapper.Create()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task GetStatement_ReturnsTheStatementWithItsLines()
    {
        var statement = _harness.AddStatement();
        _ = _harness.AddLine(statement);
        var handler = new GetBankStatementQueryHandler(_harness.Statements, _harness.Assembler);

        var dto = await handler.Handle(new GetBankStatementQuery(statement.Id), CancellationToken.None);

        Assert.Single(dto.Lines!);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetBankStatementQuery(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ReconcileStatement_ReconcilesSavesAndReturnsTheStatement()
    {
        _ = _harness.AddBank();
        _ = _harness.AddInvoice("INV-1");
        var statement = _harness.AddStatement();
        _ = _harness.AddLine(statement, description: "INV-1");
        var handler = new ReconcileBankStatementCommandHandler(_harness.Statements, _harness.Reconciler, _harness.Assembler, _harness.UnitOfWork.Object, _academy.Object);

        var dto = await handler.Handle(new ReconcileBankStatementCommand(statement.Id), CancellationToken.None);

        Assert.Equal((BankingVocabulary.Reconciled, 1), (dto.Status, dto.ReconciledEntries));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _academy.Verify(a => a.PublishAsync(AcademyErpEvents.BankReconciliationCompleted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Once);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ReconcileBankStatementCommand(Guid.NewGuid()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ImportStatement_ImportsTheFileAndReturnsTheStatement()
    {
        var xml = BankingHarness.Camt("CH9300762011623852957", BankingHarness.Entry("CRDT", "60.00", "Payment"));
        var handler = new ImportBankStatementCommandHandler(_harness.Importer, _harness.Assembler);

        var dto = await handler.Handle(new ImportBankStatementCommand("a.xml", xml, "false"), CancellationToken.None);

        Assert.Equal((1, BankingVocabulary.Camt053), (dto.Lines!.Count, dto.SourceFormat));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ImportIso20022_ReturnsTheSummaryOfTheImport()
    {
        _ = _harness.AddBank();
        _ = _harness.AddInvoice("INV-1");
        var xml = BankingHarness.Camt("CH9300762011623852957", BankingHarness.Entry("CRDT", "60.00", "INV-1"));
        var handler = new ImportIso20022StatementCommandHandler(_harness.Importer);

        var dto = await handler.Handle(new ImportIso20022StatementCommand("a.xml", xml), CancellationToken.None);

        Assert.Equal((BankingVocabulary.Camt053, "EUR", 1, 0, 1, 100m, 150m), (dto.Format, dto.Currency, dto.Entries, dto.Duplicates, dto.Reconciled, dto.OpeningBalance, dto.ClosingBalance));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Categorize_FilesTheLineAndSaves()
    {
        var line = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 12m);
        var handler = new CategorizeBankLineCommandHandler(_harness.Reconciler, _harness.Assembler, _harness.UnitOfWork.Object);

        var dto = await handler.Handle(new CategorizeBankLineCommand(line.Id) { Category = Opt.S("tax"), Notes = Opt.S("n") }, CancellationToken.None);

        Assert.Equal((true, "tax", "n"), (dto.Reconciled, dto.ReconciliationCategory, dto.ReconciliationNotes));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _academy.Verify(a => a.PublishAsync(AcademyErpEvents.BankReconciliationCompleted, It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()), Times.Never);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Match_PaysTheInvoiceWithTheDefaultOrTheChosenHandling()
    {
        var invoice = _harness.AddInvoice(gross: 100m);
        var passive = _harness.AddPassive(total: 20m);
        var credit = _harness.AddLine(_harness.AddStatement(), amount: 90m);
        var debit = _harness.AddLine(_harness.AddStatement(), BankingVocabulary.Debit, 20m);
        var handler = new MatchBankLineCommandHandler(_harness.Reconciler, _harness.Assembler, _harness.UnitOfWork.Object);

        var first = await handler.Handle(new MatchBankLineCommand(credit.Id) { InvoiceId = new Optional<Guid?>(invoice.Id), DifferenceHandling = Opt.S("write_off") }, CancellationToken.None);
        var second = await handler.Handle(new MatchBankLineCommand(debit.Id) { InvoiceId = new Optional<Guid?>(passive.Id) }, CancellationToken.None);

        Assert.Equal((BankingVocabulary.InvoiceMatch, 90m), (first.ReconciliationType, first.ReconciledAmount));
        Assert.Equal((BankingVocabulary.PassiveInvoiceMatch, 20m), (second.ReconciliationType, second.ReconciledAmount));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Unmatch_ReopensTheLine()
    {
        var line = _harness.AddLine(_harness.AddStatement());
        line.Categorize("tax", null, null, ruleId: null);
        var handler = new UnmatchBankLineCommandHandler(_harness.Reconciler, _harness.Assembler, _harness.UnitOfWork.Object);

        var dto = await handler.Handle(new UnmatchBankLineCommand(line.Id), CancellationToken.None);

        Assert.False(dto.Reconciled);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Transactions_DefaultToTheUnreconciledLinesAndHonourTheStatus()
    {
        var statement = _harness.AddStatement();
        var open = _harness.AddLine(statement);
        var done = _harness.AddLine(statement);
        done.Categorize("tax", null, null, ruleId: null);
        var handler = new ListReconciliationTransactionsQueryHandler(_harness.Lines, _pager);

        var defaults = await handler.Handle(new ListReconciliationTransactionsQuery(), CancellationToken.None);
        var matched = await handler.Handle(new ListReconciliationTransactionsQuery(Status: "matched"), CancellationToken.None);
        var all = await handler.Handle(new ListReconciliationTransactionsQuery(Status: "all"), CancellationToken.None);

        Assert.Equal(open.Id, Assert.Single(defaults.Items).Id);
        Assert.Equal(done.Id, Assert.Single(matched.Items).Id);
        Assert.Equal(2, all.Total);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Exceptions_ListTheOpenLinesWithTheirCodeAndDefaultToUnmatched()
    {
        var statement = _harness.AddStatement();
        var plain = _harness.AddLine(statement);
        var amount = _harness.AddLine(statement);
        amount.MarkException(BankingVocabulary.AmountMismatch, Guid.NewGuid());
        var explicitUnmatched = _harness.AddLine(statement);
        explicitUnmatched.MarkException(BankingVocabulary.Unmatched, null);
        var done = _harness.AddLine(statement);
        done.Categorize("tax", null, null, ruleId: null);
        var handler = new ListReconciliationExceptionsQueryHandler(_harness.Lines, _pager);

        var everything = await handler.Handle(new ListReconciliationExceptionsQuery(), CancellationToken.None);
        var unmatched = await handler.Handle(new ListReconciliationExceptionsQuery("unmatched"), CancellationToken.None);
        var mismatched = await handler.Handle(new ListReconciliationExceptionsQuery("amount_mismatch"), CancellationToken.None);

        Assert.Equal(3, everything.Total);
        Assert.Equal([plain.Id, explicitUnmatched.Id], unmatched.Items.Select(i => i.Id));
        Assert.All(unmatched.Items, i => Assert.Equal("unmatched", i.ExceptionCode));
        Assert.Equal(amount.Id, Assert.Single(mismatched.Items).Id);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
