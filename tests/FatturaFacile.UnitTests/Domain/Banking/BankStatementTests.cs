// <copyright file="BankStatementTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankStatementTests
{
    private static readonly string Hash = new('a', BankStatement.HashLength);

    [Fact]
    public void New_StartsAsADraft()
    {
        var statement = Statement();

        Assert.Equal((BankingVocabulary.Camt053, "CH9300762011623852957", new DateOnly(2026, 7, 5), "EUR"), (statement.SourceFormat, statement.AccountIban, statement.StatementDate, statement.Currency));
        Assert.Equal((BankingVocabulary.Draft, 0, 0), (statement.Status, statement.TotalEntries, statement.DuplicateLines));
        Assert.Null(statement.ContentHash);
        Assert.Null(statement.BankAccountId);
    }

    [Fact]
    public void New_RequiresTheHeaderFields()
    {
        _ = Assert.Throws<ArgumentException>(() => new BankStatement(" ", "IBAN", new DateOnly(2026, 7, 5), "EUR"));
        _ = Assert.Throws<ArgumentException>(() => new BankStatement("camt053", " ", new DateOnly(2026, 7, 5), "EUR"));
        _ = Assert.Throws<ArgumentException>(() => new BankStatement("camt053", "IBAN", new DateOnly(2026, 7, 5), " "));
    }

    [Fact]
    public void Setters_StoreBalancesSourceAndTotals()
    {
        var statement = Statement();
        var tenant = Guid.NewGuid();
        var account = Guid.NewGuid();

        statement.AssignTenant(tenant);
        statement.SetBalances(10m, 25m);
        statement.SetSource(Hash, account);
        statement.SetTotals(3, 1, 40m, 15m);

        Assert.Equal((tenant, 10m, 25m, Hash, account), (statement.TenantId, statement.OpeningBalance, statement.ClosingBalance, statement.ContentHash, statement.BankAccountId));
        Assert.Equal((3, 1, 40m, 15m), (statement.TotalEntries, statement.DuplicateLines, statement.TotalCredits, statement.TotalDebits));
    }

    [Fact]
    public void SetTotals_RejectsNegativeNumbers()
    {
        var statement = Statement();

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => statement.SetTotals(-1, 0, 0m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => statement.SetTotals(0, -1, 0m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => statement.SetTotals(0, 0, -1m, 0m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => statement.SetTotals(0, 0, 0m, -1m));
    }

    [Theory]
    [InlineData(0, "draft")]
    [InlineData(-1, "draft")]
    [InlineData(2, "partially_reconciled")]
    [InlineData(3, "reconciled")]
    public void ApplyReconciliation_DerivesTheStatusFromTheReconciledLines(int reconciled, string expected)
    {
        var statement = Statement();
        statement.SetTotals(3, 0, 0m, 0m);

        statement.ApplyReconciliation(reconciled);

        Assert.Equal(expected, statement.Status);
    }

    private static BankStatement Statement() => new(BankingVocabulary.Camt053, "CH9300762011623852957", new DateOnly(2026, 7, 5), "EUR");
}
