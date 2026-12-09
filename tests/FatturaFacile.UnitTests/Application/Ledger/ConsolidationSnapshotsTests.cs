// <copyright file="ConsolidationSnapshotsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationSnapshotsTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();

    [Fact]
    public void Members_DescribesEveryMemberWithSnakeCaseNames()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);
        inputs.Members[1].Member.Reconfigure(80m, ConsolidationVocabulary.MethodFull, holderTenantId: inputs.Members[0].Member.MemberTenantId, -2, ConsolidationVocabulary.BasisInterimTwelveMonths, 21m);

        using var document = JsonDocument.Parse(ConsolidationSnapshots.Members(inputs));

        var parent = document.RootElement[0];
        Assert.Equal(inputs.Members[0].Member.MemberTenantId, parent.GetProperty("tenant_id").GetGuid());
        Assert.Equal("Parent", parent.GetProperty("name").GetString());
        Assert.Equal("100.0000", parent.GetProperty("ownership_percentage").GetString());
        Assert.Equal("full", parent.GetProperty("consolidation_method").GetString());
        Assert.True(parent.GetProperty("is_parent").GetBoolean());
        Assert.Equal(JsonValueKind.Null, parent.GetProperty("holder_tenant_id").ValueKind);
        Assert.Equal(0, parent.GetProperty("fiscal_year_offset_months").GetInt32());
        Assert.Equal("own_year", parent.GetProperty("consolidation_basis").GetString());
        Assert.Equal(JsonValueKind.Null, parent.GetProperty("tax_rate").ValueKind);
        Assert.Equal("EUR", parent.GetProperty("currency").GetString());
        var sub = document.RootElement[1];
        Assert.Equal("80.0000", sub.GetProperty("ownership_percentage").GetString());
        Assert.False(sub.GetProperty("is_parent").GetBoolean());
        Assert.Equal(inputs.Members[0].Member.MemberTenantId, sub.GetProperty("holder_tenant_id").GetGuid());
        Assert.Equal(-2, sub.GetProperty("fiscal_year_offset_months").GetInt32());
        Assert.Equal("interim_twelve_months", sub.GetProperty("consolidation_basis").GetString());
        Assert.Equal("21.0000", sub.GetProperty("tax_rate").GetString());
        Assert.Equal("USD", sub.GetProperty("currency").GetString());
    }

    [Fact]
    public void Mappings_ListsTheGroupAccountOfEveryMapping()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);

        using var document = JsonDocument.Parse(ConsolidationSnapshots.Mappings(inputs));

        var mapping = Assert.Single(document.RootElement.EnumerateArray());
        Assert.Equal(inputs.Mappings[0].MemberTenantId, mapping.GetProperty("member_tenant_id").GetGuid());
        Assert.Equal(inputs.Mappings[0].AccountId, mapping.GetProperty("account_id").GetGuid());
        Assert.Equal("G-INV", mapping.GetProperty("group_account_code").GetString());
        Assert.Equal("Group investment", mapping.GetProperty("group_account_name").GetString());
    }

    [Fact]
    public void Mappings_IsAnEmptyListWithoutMappings()
    {
        var inputs = ConsolidationEngineFixtures.Inputs(_group, []);

        Assert.Equal("[]", ConsolidationSnapshots.Mappings(inputs));
    }

    [Fact]
    public void Rates_ListsOnlyTheMembersInAForeignCurrency()
    {
        var inputs = ConsolidationEngineFixtures.Rich(_group);

        using var document = JsonDocument.Parse(ConsolidationSnapshots.Rates(inputs));

        var rate = Assert.Single(document.RootElement.EnumerateArray());
        Assert.Equal(inputs.Members[1].Member.MemberTenantId, rate.GetProperty("tenant_id").GetGuid());
        Assert.Equal("USD", rate.GetProperty("currency").GetString());
        Assert.Equal("EUR", rate.GetProperty("group_currency").GetString());
        Assert.Equal("0.900000", rate.GetProperty("closing_rate").GetString());
        Assert.Equal("0.800000", rate.GetProperty("average_rate").GetString());
    }

    [Fact]
    public void Inputs_DescribesThePoliciesAndTheIdentifiersOfTheInputs()
    {
        _group.SetUnrealisedProfitTax(deferredTax: true, taxRate: 24m);
        _group.SetGoodwillAmortisationYears(5);
        var inputs = ConsolidationEngineFixtures.Rich(_group);

        using var document = JsonDocument.Parse(ConsolidationSnapshots.Inputs(inputs));

        var policies = document.RootElement.GetProperty("policies");
        Assert.Equal("keep_difference", policies.GetProperty("elimination_difference_policy").GetString());
        Assert.Equal("none", policies.GetProperty("goodwill_method").GetString());
        Assert.Equal(5, policies.GetProperty("goodwill_amortisation_years").GetInt32());
        Assert.False(policies.GetProperty("require_account_mapping").GetBoolean());
        Assert.True(policies.GetProperty("deferred_tax_on_unrealised_profit").GetBoolean());
        Assert.Equal("24.0000", policies.GetProperty("unrealised_profit_tax_rate").GetString());
        Assert.Equal("pro_rata", policies.GetProperty("fair_value_first_year_rule").GetString());
        Assert.Equal("historical", policies.GetProperty("goodwill_translation").GetString());
        Assert.Equal("consolidation_reserve", policies.GetProperty("negative_goodwill_treatment").GetString());
        Assert.Equal(inputs.Relations[0].Relation.Id, Assert.Single(document.RootElement.GetProperty("relations").EnumerateArray()).GetGuid());
        Assert.Equal(inputs.Acquisitions[0].Acquisition.Id, Assert.Single(document.RootElement.GetProperty("acquisitions").EnumerateArray()).GetGuid());
        Assert.Equal(inputs.Dividends[0].Id, Assert.Single(document.RootElement.GetProperty("dividends").EnumerateArray()).GetGuid());
        Assert.Equal(inputs.Transactions[0].Transaction.Id, Assert.Single(document.RootElement.GetProperty("transactions").EnumerateArray()).GetGuid());
    }

    [Fact]
    public void Inputs_WritesNullsForTheOptionalPolicies()
    {
        var inputs = ConsolidationEngineFixtures.Inputs(_group, []);

        using var document = JsonDocument.Parse(ConsolidationSnapshots.Inputs(inputs));

        var policies = document.RootElement.GetProperty("policies");
        Assert.Equal(JsonValueKind.Null, policies.GetProperty("goodwill_amortisation_years").ValueKind);
        Assert.Equal(JsonValueKind.Null, policies.GetProperty("unrealised_profit_tax_rate").ValueKind);
        Assert.Equal(0, document.RootElement.GetProperty("relations").GetArrayLength());
    }

    [Fact]
    public void Warnings_WritesTheMessagesAsAList() =>
        Assert.Equal("""["first","second"]""", ConsolidationSnapshots.Warnings(["first", "second"]));

    [Fact]
    public void Totals_WritesTheFiguresWithTheirOwnNames()
    {
        var figures = new Dictionary<string, object>(StringComparer.Ordinal) { ["total_assets"] = "1.0000", ["is_balanced"] = true };

        Assert.Equal(/*lang=json,strict*/ """{"total_assets":"1.0000","is_balanced":true}""", ConsolidationSnapshots.Totals(figures));
    }

    [Fact]
    public void Methods_RejectNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Members(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Mappings(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Rates(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Inputs(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Warnings(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ConsolidationSnapshots.Totals(null!));
    }
}
