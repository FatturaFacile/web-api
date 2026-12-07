// <copyright file="BankReconciliationRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;

namespace FatturaFacile.UnitTests.Domain.Banking;

public sealed class BankReconciliationRuleTests
{
    private static readonly string Key = new('c', BankStatement.HashLength);

    [Fact]
    public void New_TakesTheDefinition()
    {
        var rule = new BankReconciliationRule(new BankRuleDefinition { Name = " Fees ", Category = "bank_fee", LedgerAccountCode = "6570", Priority = 5, IsActive = false });

        Assert.Equal(("Fees", "bank_fee", "6570", 5, false), (rule.Name, rule.Category, rule.LedgerAccountCode, rule.Priority, rule.IsActive));
        Assert.Null(rule.TenantId);
    }

    [Fact]
    public void New_RequiresADefinitionWithANameAndACategory()
    {
        _ = Assert.Throws<ArgumentNullException>(() => new BankReconciliationRule(null!));
        _ = Assert.Throws<ArgumentException>(() => new BankReconciliationRule(new BankRuleDefinition { Name = " ", Category = "bank_fee" }));
        _ = Assert.Throws<ArgumentException>(() => new BankReconciliationRule(new BankRuleDefinition { Name = "Fees", Category = " " }));
    }

    [Fact]
    public void Configure_ReplacesTheContentAndAssignTenantStoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var rule = new BankReconciliationRule(new BankRuleDefinition { Name = "Fees", Category = "bank_fee" });

        rule.AssignTenant(tenant);
        rule.Configure(new BankRuleDefinition { Name = "Rent", Category = "other", Direction = "debit", ExpectedAmount = 900m, AmountTolerance = 1m, MinAmount = 1m, MaxAmount = 2000m, ReferenceContains = "R", DescriptionContains = "D", CounterpartyIban = "CH93", CounterpartyNameContains = "N" });

        Assert.Equal((tenant, "Rent", "other", "debit", 900m, 1m), (rule.TenantId, rule.Name, rule.Category, rule.Direction, rule.ExpectedAmount, rule.AmountTolerance));
        Assert.Equal((1m, 2000m, "R", "D", "CH93", "N"), (rule.MinAmount, rule.MaxAmount, rule.ReferenceContains, rule.DescriptionContains, rule.CounterpartyIban, rule.CounterpartyNameContains));
        _ = Assert.Throws<ArgumentNullException>(() => rule.Configure(null!));
    }

    [Fact]
    public void Matches_AnActiveRuleWithoutConditionsMatchesEveryLine() =>
        Assert.True(Rule(new BankRuleDefinition { Name = "All", Category = "other" }).Matches(Line()));

    [Fact]
    public void Matches_AnInactiveRuleMatchesNothing() =>
        Assert.False(Rule(new BankRuleDefinition { Name = "Off", Category = "other", IsActive = false }).Matches(Line()));

    [Fact]
    public void Matches_ChecksTheDirection()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Debits", Category = "other", Direction = "debit" });

        Assert.False(rule.Matches(Line("credit")));
        Assert.True(rule.Matches(Line("debit")));
    }

    [Fact]
    public void Matches_ChecksTheExpectedAmountWithItsTolerance()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Exact", Category = "other", ExpectedAmount = 50m, AmountTolerance = 2m });

        Assert.True(rule.Matches(Line(amount: 51.5m)));
        Assert.False(rule.Matches(Line(amount: 53m)));
    }

    [Fact]
    public void Matches_ChecksTheAmountRange()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Range", Category = "other", MinAmount = 10m, MaxAmount = 20m });

        Assert.False(rule.Matches(Line(amount: 9m)));
        Assert.True(rule.Matches(Line(amount: 15m)));
        Assert.False(rule.Matches(Line(amount: 21m)));
    }

    [Fact]
    public void Matches_ChecksTheTextConditionsIgnoringCase()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Text", Category = "other", ReferenceContains = "e2e", DescriptionContains = "monthly", CounterpartyNameContains = "bank" });

        Assert.True(rule.Matches(Line(reference: "E2E-1", description: "Monthly fee", counterpart: "The Bank AG")));
        Assert.False(rule.Matches(Line(reference: "E2E-1", description: "Monthly fee", counterpart: "Other")));
        Assert.False(rule.Matches(Line(reference: "E2E-1", description: null, counterpart: "The Bank AG")));
    }

    [Fact]
    public void Matches_ReadsTheStructuredReferenceWhenThereIsNoOtherReference()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Qr", Category = "other", ReferenceContains = "RF18" });
        var line = Line();
        line.SetDetails(reference: null, "RF18539007547034", null, null, null, null, 0m);

        Assert.True(rule.Matches(line));
    }

    [Fact]
    public void Matches_ComparesTheCounterpartyIbanWithoutSpaces()
    {
        var rule = Rule(new BankRuleDefinition { Name = "Iban", Category = "other", CounterpartyIban = "ch93 0076 2011" });

        Assert.True(rule.Matches(Line(iban: "CH9300762011")));
        Assert.False(rule.Matches(Line(iban: "CH9300762012")));
        Assert.False(rule.Matches(Line()));
    }

    [Fact]
    public void Matches_RejectsANullLine() =>
        Assert.Throws<ArgumentNullException>(() => Rule(new BankRuleDefinition { Name = "All", Category = "other" }).Matches(null!));

    private static BankReconciliationRule Rule(BankRuleDefinition definition) => new(definition);

    private static BankStatementLine Line(string direction = "credit", decimal amount = 60m, string? reference = null, string? description = null, string? counterpart = null, string? iban = null)
    {
        var line = new BankStatementLine(Guid.NewGuid(), 1, new DateOnly(2026, 7, 5), direction, amount, "EUR", Key);
        line.SetDetails(reference, qrReference: null, description, counterpart, iban, entryReference: null, feeAmount: 0m);
        return line;
    }
}
