// <copyright file="ConsolidationSyntheticAccountsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationSyntheticAccountsTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();

    [Fact]
    public void Difference_BooksTheAmountOnTheDifferenceAccountOfTheGroup()
    {
        _group.SetAccountCodes("CTA", "MY-DIFF", "EQM-PL", "EQM-RES");

        var line = ConsolidationSyntheticAccounts.Difference(_group, 12.5m);

        Assert.Null(line.EntityTenantId);
        Assert.Equal("MY-DIFF", line.AccountCode);
        Assert.Equal("Consolidation difference", line.AccountName);
        Assert.Equal(LedgerAccountTypes.Equity, line.AccountType);
        Assert.Equal(12.5m, line.Net);
    }

    [Theory]
    [InlineData(ConsolidationVocabulary.RoleGoodwill, "CONS-GW", "Goodwill", LedgerAccountTypes.Asset)]
    [InlineData(ConsolidationVocabulary.RoleGoodwillAmortisation, "CONS-GW-AMORT", "Goodwill amortisation", LedgerAccountTypes.Expense)]
    [InlineData(ConsolidationVocabulary.RoleGoodwillImpairment, "CONS-GW-IMP", "Goodwill impairment", LedgerAccountTypes.Expense)]
    [InlineData(ConsolidationVocabulary.RoleNegativeGoodwill, "CONS-NEG-GW", "Negative goodwill", LedgerAccountTypes.Liability)]
    [InlineData(ConsolidationVocabulary.RoleMinorityInterest, "CONS-MINORITY", "Minority interest", LedgerAccountTypes.Equity)]
    [InlineData(ConsolidationVocabulary.RoleMinorityResult, "CONS-MINORITY-PL", "Result attributable to minority interest", LedgerAccountTypes.Expense)]
    [InlineData(ConsolidationVocabulary.RoleDeferredTax, "CONS-DTA", "Deferred tax", LedgerAccountTypes.Asset)]
    [InlineData(ConsolidationVocabulary.RoleUnrealisedProfit, "CONS-UPR", "Tax effect of unrealised profit", LedgerAccountTypes.Expense)]
    public void Line_DescribesEveryRoleWithItsDefaultCode(string role, string code, string name, string type)
    {
        var entity = Guid.NewGuid();

        var line = ConsolidationSyntheticAccounts.Line(_group, role, entity, -7m);

        Assert.Equal(entity, line.EntityTenantId);
        Assert.Equal(code, line.AccountCode);
        Assert.Equal(name, line.AccountName);
        Assert.Equal(type, line.AccountType);
        Assert.Equal(-7m, line.Net);
    }

    [Fact]
    public void Line_UsesTheCodeConfiguredOnTheGroup()
    {
        _group.OverrideSyntheticAccounts(new Dictionary<string, string?> { [ConsolidationVocabulary.RoleGoodwill] = "MY-GW" });

        var line = ConsolidationSyntheticAccounts.Line(_group, ConsolidationVocabulary.RoleGoodwill, entityTenantId: null, 1m);

        Assert.Equal("MY-GW", line.AccountCode);
        Assert.Null(line.EntityTenantId);
    }

    [Fact]
    public void Line_AllowsTheTypeToBeOverridden()
    {
        var line = ConsolidationSyntheticAccounts.Line(_group, ConsolidationVocabulary.RoleNegativeGoodwill, entityTenantId: null, 1m, LedgerAccountTypes.Revenue);

        Assert.Equal(LedgerAccountTypes.Revenue, line.AccountType);
        Assert.Equal("CONS-NEG-GW", line.AccountCode);
    }

    [Fact]
    public void Line_RefusesAnUnknownRole() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ConsolidationSyntheticAccounts.Line(_group, "unknown", entityTenantId: null, 1m));

    [Fact]
    public void Methods_RejectNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSyntheticAccounts.Difference(null!, 1m));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSyntheticAccounts.Line(null!, ConsolidationVocabulary.RoleGoodwill, entityTenantId: null, 1m));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSyntheticAccounts.Line(_group, null!, entityTenantId: null, 1m));
    }
}
