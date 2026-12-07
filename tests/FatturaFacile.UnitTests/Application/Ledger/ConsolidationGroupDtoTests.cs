// <copyright file="ConsolidationGroupDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationGroupDtoTests
{
    [Fact]
    public void From_ShowsTheDefaultsAndEverySyntheticRole()
    {
        var group = new ConsolidationGroup("Group", "EUR");

        var dto = ConsolidationGroupDto.From(group, members: null, relations: null);

        Assert.Equal((group.Id, "Group", "EUR", "CONS-CTA", "CONS-DIFF", "CONS-EQM-PL", "CONS-EQM-RES"), (dto.Id, dto.Name, dto.GroupCurrency, dto.TranslationReserveCode, dto.ConsolidationDifferenceCode, dto.EquityMethodResultCode, dto.EquityMethodReserveCode));
        Assert.Equal(("keep_difference", "none", "pro_rata", "historical", "consolidation_reserve"), (dto.EliminationDifferencePolicy, dto.GoodwillMethod, dto.FairValueFirstYearRule, dto.GoodwillTranslation, dto.NegativeGoodwillTreatment));
        Assert.Null(dto.GoodwillAmortisationYears);
        Assert.Null(dto.UnrealisedProfitTaxRate);
        Assert.Null(dto.Notes);
        Assert.True(dto.IsActive);
        Assert.Null(dto.Members);
        Assert.Null(dto.Relations);
        Assert.Equal(ConsolidationVocabulary.SyntheticDefaults, dto.SyntheticAccounts);
    }

    [Fact]
    public void From_ShowsTheConfiguredValuesAndOverrides()
    {
        var group = new ConsolidationGroup("Group", "EUR");
        group.SetGoodwillAmortisationYears(10);
        group.SetUnrealisedProfitTax(deferredTax: true, 24m);
        group.SetMappingRequired(required: true);
        group.SetActive(active: false);
        group.Annotate("N");
        group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal) { [ConsolidationVocabulary.RoleGoodwill] = "GW" });
        var member = ConsolidationMemberDto.From(new ConsolidationMember(group.Id, Guid.NewGuid(), 100m, "full"), "M");
        var relation = IntercompanyRelationDto.From(new IntercompanyRelation(group.Id, Guid.NewGuid(), Guid.NewGuid()), mappings: null);

        var dto = ConsolidationGroupDto.From(group, [member], [relation]);

        Assert.Equal((10, "24.0000", true, true, false, "N"), (dto.GoodwillAmortisationYears, dto.UnrealisedProfitTaxRate, dto.DeferredTaxOnUnrealisedProfit, dto.RequireAccountMapping, dto.IsActive, dto.Notes));
        Assert.Equal("GW", dto.SyntheticAccounts[ConsolidationVocabulary.RoleGoodwill]);
        Assert.Equal("CONS-DTA", dto.SyntheticAccounts[ConsolidationVocabulary.RoleDeferredTax]);
        Assert.Single(dto.Members!);
        Assert.Single(dto.Relations!);
    }

    [Fact]
    public void From_RejectsANullGroup() =>
        Assert.Throws<ArgumentNullException>(() => ConsolidationGroupDto.From(null!, members: null, relations: null));
}
