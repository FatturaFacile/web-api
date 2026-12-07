// <copyright file="BankStatementImporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class BankStatementImporterTests
{
    private const string Iban = "CH9300762011623852957";

    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Import_StoresTheStatementItsLinesAndTheTotals()
    {
        var bank = _harness.AddBank();
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment", "R1"), BankingHarness.Entry("DBIT", "10.00", "Fee", "R2"));

        var result = await _harness.Importer.ImportAsync(xml, autoReconcile: false, CancellationToken.None);

        var statement = Assert.Single(_harness.Statements.Items);
        Assert.Same(statement, result.Statement);
        Assert.Equal((0, 0), (result.Duplicates, result.Reconciled));
        Assert.Equal((bank.Id, 2, 60m, 10m, 64), (statement.BankAccountId, statement.TotalEntries, statement.TotalCredits, statement.TotalDebits, statement.ContentHash!.Length));
        Assert.Equal([1, 2], _harness.Lines.Items.Select(l => l.LineNumber));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Fact]
    public async Task Import_ReconcilesTheLinesWhenAskedTo()
    {
        _ = _harness.AddBank();
        _ = _harness.AddInvoice("INV-1");
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment INV-1"));

        var result = await _harness.Importer.ImportAsync(xml, autoReconcile: true, CancellationToken.None);

        Assert.Equal(1, result.Reconciled);
        Assert.Equal(BankingVocabulary.Reconciled, result.Statement.Status);
    }

    [Fact]
    public async Task Import_SkipsTheLinesThatWereImportedBefore()
    {
        var first = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment", "R1"));
        var second = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment", "R1"), BankingHarness.Entry("CRDT", "5.00", "Other", "R3"));
        _ = await _harness.Importer.ImportAsync(first, autoReconcile: false, CancellationToken.None);

        var result = await _harness.Importer.ImportAsync(second, autoReconcile: true, CancellationToken.None);

        Assert.Equal((1, 1), (result.Duplicates, result.Statement.TotalEntries));
        Assert.Equal(2, _harness.Lines.Items.Count);
    }

    [Fact]
    public async Task Import_ASecondFileWithOnlyKnownLinesReconcilesNothing()
    {
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment", "R1"));
        _ = await _harness.Importer.ImportAsync(xml, autoReconcile: false, CancellationToken.None);

        var result = await _harness.Importer.ImportAsync(xml.Replace("</Stmt>", "<!-- changed --></Stmt>", StringComparison.Ordinal), autoReconcile: true, CancellationToken.None);

        Assert.Equal((1, 0, 0), (result.Duplicates, result.Statement.TotalEntries, result.Reconciled));
    }

    [Fact]
    public async Task Import_RefusesTheSameFileTwice()
    {
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment"));
        _ = await _harness.Importer.ImportAsync(xml, autoReconcile: false, CancellationToken.None);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Importer.ImportAsync(xml, autoReconcile: false, CancellationToken.None));

        Assert.Equal(BankStatementImporter.DuplicateFileCode, error.Code);
    }

    [Theory]
    [InlineData("IBAN CBI flat file")]
    [InlineData("")]
    public async Task Import_RefusesAFileThatIsNotXml(string content)
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Importer.ImportAsync(content, autoReconcile: false, CancellationToken.None));

        Assert.Equal(BankStatementImporter.UnsupportedFormatCode, error.Code);
    }

    [Fact]
    public async Task Import_RefusesBrokenXmlAndNull()
    {
        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Importer.ImportAsync("<broken", autoReconcile: false, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Importer.ImportAsync(null!, autoReconcile: false, CancellationToken.None));
    }

    [Fact]
    public async Task Import_KeepsTheStatementOfAnUnknownAccountWithoutALink()
    {
        var xml = BankingHarness.Camt(Iban, BankingHarness.Entry("CRDT", "60.00", "Payment"));

        var result = await _harness.Importer.ImportAsync(xml, autoReconcile: false, CancellationToken.None);

        Assert.Null(result.Statement.BankAccountId);
    }
}
