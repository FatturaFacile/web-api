// <copyright file="EnasarcoPrincipalStatementServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoPrincipalStatementServiceTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task GenerateAsync_BooksThePrincipalShareOnTheLastDayOfTheQuarter()
    {
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter();
        var agent = Guid.NewGuid();
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 2, 10), 600m);

        var statements = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        var statement = Assert.Single(statements);
        Assert.Equal((agent, 1, 600m, 0m, 600m, 30m, 30m, 60m), (statement.ContactId, statement.Documents, statement.Commissions, statement.SubjectBefore, statement.SubjectBase, statement.AgentWithheld, statement.PrincipalAmount, statement.TotalDue));
        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal((JournalTypes.EnasarcoPrincipalStatementSource, (Guid?)statement.Id, new DateOnly(2026, 3, 31), statement.JournalEntryId), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate, (Guid?)entry.Id));
        Assert.Equal(
            [(_harness.Expense.Id, 30m, 0m), (_harness.Payables.Id, 0m, 30m)],
            _harness.Journals.Lines.Items.OrderBy(l => l.LineNumber).Select(l => (l.AccountId, l.DebitAmount, l.CreditAmount)));
        Assert.Single(_harness.Statements.Items);
    }

    [Fact]
    public async Task GenerateAsync_CarriesTheCeilingToTheNextQuarter()
    {
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter();
        var agent = Guid.NewGuid();
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 2, 10), 600m);
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 5, 10), 600m);
        _ = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        var statements = await _harness.Service.GenerateAsync(2026, 2, "single_mandate", [], CancellationToken.None);

        var statement = Assert.Single(statements);
        Assert.Equal((600m, 400m, 20m), (statement.SubjectBefore, statement.SubjectBase, statement.PrincipalAmount));
        Assert.Equal(new DateOnly(2026, 6, 30), _harness.Journals.Entries.Items.Max(e => e.PostingDate));
    }

    [Fact]
    public async Task GenerateAsync_LeavesAnExistingStatementAsItIsAndBooksNothingTwice()
    {
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter();
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2026, 2, 10), 600m);
        var first = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        var again = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        Assert.Equal(first.Single().Id, Assert.Single(again).Id);
        _ = Assert.Single(_harness.Journals.Entries.Items);
        _ = Assert.Single(_harness.Statements.Items);
    }

    [Fact]
    public async Task GenerateAsync_AnExhaustedCeilingBooksNothing()
    {
        _ = _harness.AddParameter();
        var agent = Guid.NewGuid();
        _ = _harness.AddStatement(2026, 1, agent, 1000m);
        _ = _harness.AddInvoice(agent, new DateOnly(2026, 5, 10), 500m);

        var statements = await _harness.Service.GenerateAsync(2026, 2, "single_mandate", [], CancellationToken.None);

        var statement = Assert.Single(statements);
        Assert.Equal((0m, 0m), (statement.SubjectBase, statement.TotalDue));
        Assert.Null(statement.JournalEntryId);
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task GenerateAsync_NoAgentsInTheQuarterGeneratesNothing()
    {
        _ = _harness.AddParameter();

        var statements = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        Assert.Empty(statements);
    }

    [Fact]
    public async Task GenerateAsync_ReturnsTheStatementsOfTheQuarterOfOtherAgentTypesToo()
    {
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter();
        _ = _harness.AddStatement(2026, 1, Guid.NewGuid(), 100m, "multi_mandate");

        var statements = await _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None);

        Assert.Equal("multi_mandate", Assert.Single(statements).AgentType);
    }

    [Fact]
    public async Task GenerateAsync_MissingParametersAreRefusedOnTheAgentTypeField()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None));

        Assert.Contains("agent_type", error.Errors.Keys);
    }

    [Fact]
    public async Task GenerateAsync_AnExtraAgentTypeWithoutParametersIsRefused()
    {
        _ = _harness.AddParameter();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.GenerateAsync(2026, 1, "single_mandate", ["multi_mandate", "single_mandate"], CancellationToken.None));

        Assert.Contains("[multi_mandate]", Assert.Single(error.Errors["agent_type"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task GenerateAsync_WithoutPostingAccountsIsRefused()
    {
        _ = _harness.AddParameter();
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2026, 2, 10), 600m);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.GenerateAsync(2026, 1, "single_mandate", [], CancellationToken.None));
    }

    [Fact]
    public async Task GenerateAsync_WithoutAFiscalPeriodIsRefused()
    {
        _harness.ConfigurePostingAccounts();
        _ = _harness.AddParameter(2027);
        _ = _harness.AddInvoice(Guid.NewGuid(), new DateOnly(2027, 2, 10), 600m);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Service.GenerateAsync(2027, 1, "single_mandate", [], CancellationToken.None));
    }

    [Fact]
    public async Task GenerateAsync_RejectsMissingArguments()
    {
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.GenerateAsync(2026, 1, null!, [], CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service.GenerateAsync(2026, 1, "single_mandate", null!, CancellationToken.None));
    }
}
