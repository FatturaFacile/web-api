// <copyright file="ReconciliationLinePagerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Banking;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

public sealed class ReconciliationLinePagerTests
{
    private readonly BankingHarness _harness = new();
    private readonly ReconciliationLinePager _pager = new(new FakeQueryExecutor(), TestMapper.Create());

    [Theory]
    [InlineData("12", true, 12)]
    [InlineData("-3", true, -3)]
    [InlineData("x", false, 0)]
    [InlineData(null, false, 0)]
    public void TryReadInt_ParsesIntegers(string? text, bool valid, int expected)
    {
        Assert.Equal(valid, ReconciliationLinePager.TryReadInt(text, out var value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void Filter_NarrowsByDirectionStatementAndSearch()
    {
        var first = _harness.AddStatement();
        var second = _harness.AddStatement();
        var match = _harness.AddLine(first, BankingVocabulary.Debit, 5m, "Monthly FEE", counterpart: "Bank");
        _ = _harness.AddLine(first, BankingVocabulary.Credit, 5m, "Monthly fee");
        _ = _harness.AddLine(second, BankingVocabulary.Debit, 5m, "Monthly fee");
        _ = _harness.AddLine(first, BankingVocabulary.Debit, 5m, "Other");

        var filtered = ReconciliationLinePager.Filter(_harness.Lines.Query(), new ListReconciliationTransactionsQuery(Direction: "debit", StatementId: first.Id.ToString(), Search: " fee ")).ToList();

        Assert.Same(match, Assert.Single(filtered));
    }

    [Fact]
    public void Filter_SearchesTheReferenceAndTheCounterpartyToo()
    {
        var statement = _harness.AddStatement();
        var byReference = _harness.AddLine(statement, reference: "REF-XYZ");
        var byName = _harness.AddLine(statement, counterpart: "Acme XYZ");
        _ = _harness.AddLine(statement, description: "nothing");

        var found = ReconciliationLinePager.Filter(_harness.Lines.Query(), new ListReconciliationTransactionsQuery(Search: "xyz")).ToList();

        Assert.Equal([byReference, byName], found);
    }

    [Fact]
    public void Filter_KeepsEverythingWithoutFiltersAndChecksItsArguments()
    {
        _ = _harness.AddLine(_harness.AddStatement());

        Assert.Single(ReconciliationLinePager.Filter(_harness.Lines.Query(), new ListReconciliationTransactionsQuery(StatementId: "not a guid", Search: "  ")));
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationLinePager.Filter(null!, new ListReconciliationTransactionsQuery()));
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationLinePager.Filter(_harness.Lines.Query(), null!));
    }

    [Fact]
    public async Task Page_ReturnsTheRequestedSliceNewestFirst()
    {
        var statement = _harness.AddStatement();
        for (var i = 0; i < 7; i++)
        {
            _ = _harness.AddLine(statement, amount: i + 1);
        }

        var page = await _pager.PageAsync(_harness.Lines.Query(), new ListReconciliationTransactionsQuery(Page: "2", PerPage: "5"), CancellationToken.None);

        Assert.Equal((7, 2, 5, 2), (page.Total, page.CurrentPage, page.PerPage, page.Items.Count));
        Assert.Equal([6m, 7m], page.Items.Select(l => l.Amount));
    }

    [Fact]
    public async Task Page_UsesTheDefaultsForMissingOrInvalidNumbers()
    {
        _ = _harness.AddLine(_harness.AddStatement());

        var page = await _pager.PageAsync(_harness.Lines.Query(), new ListReconciliationTransactionsQuery(Page: "x", PerPage: "y"), CancellationToken.None);

        Assert.Equal((1, ReconciliationLinePager.DefaultPerPage, 1), (page.CurrentPage, page.PerPage, page.Items.Count));
    }

    [Fact]
    public async Task Page_ChecksItsArguments()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _pager.PageAsync(null!, new ListReconciliationTransactionsQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _pager.PageAsync(_harness.Lines.Query(), null!, CancellationToken.None));
    }
}
