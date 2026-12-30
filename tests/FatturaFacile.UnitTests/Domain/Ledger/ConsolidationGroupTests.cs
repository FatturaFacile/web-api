// <copyright file="ConsolidationGroupTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ConsolidationGroupTests
{
    [Fact]
    public void New_StartsFromTheDefaults()
    {
        var group = new ConsolidationGroup(" Group ", "eur");

        Assert.Equal(("Group", "EUR"), (group.Name, group.GroupCurrency));
        Assert.Equal(("CONS-CTA", "CONS-DIFF", "CONS-EQM-PL", "CONS-EQM-RES"), (group.TranslationReserveCode, group.ConsolidationDifferenceCode, group.EquityMethodResultCode, group.EquityMethodReserveCode));
        Assert.Equal(("keep_difference", "none", "pro_rata", "historical", "consolidation_reserve"), (group.EliminationDifferencePolicy, group.GoodwillMethod, group.FairValueFirstYearRule, group.GoodwillTranslation, group.NegativeGoodwillTreatment));
        Assert.True(group.IsActive);
        Assert.False(group.RequireAccountMapping);
        Assert.False(group.DeferredTaxOnUnrealisedProfit);
        Assert.Null(group.GoodwillAmortisationYears);
        Assert.Null(group.UnrealisedProfitTaxRate);
        Assert.Null(group.Notes);
        Assert.Empty(group.SyntheticAccounts);
        Assert.Null(group.TenantId);
    }

    [Fact]
    public void New_RejectsABadNameOrCurrency()
    {
        Assert.Throws<ArgumentException>(() => new ConsolidationGroup(" ", "EUR"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGroup(new string('n', ConsolidationGroup.NameMaxLength + 1), "EUR"));
        Assert.Throws<ArgumentException>(() => new ConsolidationGroup("G", "EU"));
        Assert.Throws<ArgumentException>(() => new ConsolidationGroup("G", "E1R"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGroup("G", "EURO"));
    }

    [Fact]
    public void AssignTenant_SetsTheOwner()
    {
        var group = new ConsolidationGroup("G", "EUR");
        var tenant = Guid.NewGuid();

        group.AssignTenant(tenant);

        Assert.Equal(tenant, group.TenantId);
    }

    [Fact]
    public void RenameAndChangeCurrency_ReplaceTheValues()
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.Rename("H");
        group.ChangeCurrency("chf");

        Assert.Equal(("H", "CHF"), (group.Name, group.GroupCurrency));
        Assert.Throws<ArgumentException>(() => group.Rename(" "));
        Assert.Throws<ArgumentException>(() => group.ChangeCurrency("12"));
    }

    [Fact]
    public void SetAccountCodes_ReplacesTheFourCodes()
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.SetAccountCodes("A", "B", "C", "D");

        Assert.Equal(("A", "B", "C", "D"), (group.TranslationReserveCode, group.ConsolidationDifferenceCode, group.EquityMethodResultCode, group.EquityMethodReserveCode));
        Assert.Throws<ArgumentException>(() => group.SetAccountCodes(" ", "B", "C", "D"));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetAccountCodes("A", new string('x', 41), "C", "D"));
    }

    [Fact]
    public void SetPolicies_ReplacesThePoliciesAndChecksEachVocabulary()
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.SetPolicies("post_to_difference_account", "straight_line", "full_year", "closing", "immediate_income");

        Assert.Equal(("post_to_difference_account", "straight_line", "full_year", "closing", "immediate_income"), (group.EliminationDifferencePolicy, group.GoodwillMethod, group.FairValueFirstYearRule, group.GoodwillTranslation, group.NegativeGoodwillTreatment));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetPolicies("x", "none", "pro_rata", "historical", "consolidation_reserve"));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetPolicies("keep_difference", "x", "pro_rata", "historical", "consolidation_reserve"));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetPolicies("keep_difference", "none", "x", "historical", "consolidation_reserve"));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetPolicies("keep_difference", "none", "pro_rata", "x", "consolidation_reserve"));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SetPolicies("keep_difference", "none", "pro_rata", "historical", "x"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(1)]
    [InlineData(100)]
    public void SetGoodwillAmortisationYears_AcceptsNullAndTheRange(int? years)
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.SetGoodwillAmortisationYears(years);

        Assert.Equal(years, group.GoodwillAmortisationYears);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void SetGoodwillAmortisationYears_RejectsValuesOutOfRange(int years) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGroup("G", "EUR").SetGoodwillAmortisationYears(years));

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(100)]
    public void SetUnrealisedProfitTax_AcceptsNullAndTheRange(int? rate)
    {
        var group = new ConsolidationGroup("G", "EUR");
        decimal? value = rate;

        group.SetUnrealisedProfitTax(deferredTax: true, value);

        Assert.True(group.DeferredTaxOnUnrealisedProfit);
        Assert.Equal(value, group.UnrealisedProfitTaxRate);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(100.01)]
    public void SetUnrealisedProfitTax_RejectsRatesOutOfRange(double rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new ConsolidationGroup("G", "EUR").SetUnrealisedProfitTax(deferredTax: false, Math.Round((decimal)rate, 8, MidpointRounding.ToEven)));

    [Fact]
    public void Flags_AreSetAndNotesAnnotated()
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.SetMappingRequired(required: true);
        group.SetActive(active: false);
        group.Annotate(" N ");

        Assert.True(group.RequireAccountMapping);
        Assert.False(group.IsActive);
        Assert.Equal("N", group.Notes);
        group.Annotate(null);
        Assert.Null(group.Notes);
        Assert.Throws<ArgumentOutOfRangeException>(() => group.Annotate(new string('t', ConsolidationGroup.NotesMaxLength + 1)));
    }

    [Fact]
    public void OverrideSyntheticAccounts_SetsRemovesAndIgnoresUnknownRoles()
    {
        var group = new ConsolidationGroup("G", "EUR");

        group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            [ConsolidationVocabulary.RoleGoodwill] = " GW-X ",
            [ConsolidationVocabulary.RoleDeferredTax] = "DT-X",
            ["unknown"] = "ZZ",
        });

        Assert.Equal(2, group.SyntheticAccounts.Count);
        Assert.Equal("GW-X", group.SyntheticCode(ConsolidationVocabulary.RoleGoodwill));
        Assert.Equal("CONS-NEG-GW", group.SyntheticCode(ConsolidationVocabulary.RoleNegativeGoodwill));

        group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal) { [ConsolidationVocabulary.RoleGoodwill] = " " });

        Assert.Equal("CONS-GW", group.SyntheticCode(ConsolidationVocabulary.RoleGoodwill));
        Assert.Single(group.SyntheticAccounts);
    }

    [Fact]
    public void OverrideSyntheticAccounts_RejectsNullAndTooLongCodes()
    {
        var group = new ConsolidationGroup("G", "EUR");

        Assert.Throws<ArgumentNullException>(() => group.OverrideSyntheticAccounts(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal) { [ConsolidationVocabulary.RoleGoodwill] = new string('c', 41) }));
    }

    [Fact]
    public void SyntheticCode_RejectsNullAndUnknownRoles()
    {
        var group = new ConsolidationGroup("G", "EUR");

        Assert.Throws<ArgumentNullException>(() => group.SyntheticCode(null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => group.SyntheticCode("unknown"));
    }
}
