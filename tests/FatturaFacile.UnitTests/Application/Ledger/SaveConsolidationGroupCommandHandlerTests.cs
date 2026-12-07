// <copyright file="SaveConsolidationGroupCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveConsolidationGroupCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_CreatesAGroupWithTheDefaults()
    {
        var dto = await Handler().Handle(new SaveConsolidationGroupCommand { Name = new Optional<string?>("Group"), GroupCurrency = new Optional<string?>("chf") }, CancellationToken.None);

        var stored = Assert.Single(_harness.Groups.Added);
        Assert.Equal((stored.Id, "Group", "CHF", "CONS-CTA", "keep_difference", "none", "pro_rata", "historical", "consolidation_reserve", true), (dto.Id, dto.Name, dto.GroupCurrency, dto.TranslationReserveCode, dto.EliminationDifferencePolicy, dto.GoodwillMethod, dto.FairValueFirstYearRule, dto.GoodwillTranslation, dto.NegativeGoodwillTreatment, dto.IsActive));
        Assert.Empty(dto.Members!);
        Assert.Null(dto.Relations);
        Assert.Equal("CONS-GW", dto.SyntheticAccounts["goodwill"]);
    }

    [Fact]
    public async Task Handle_CreatesAGroupWithEveryFieldSent()
    {
        var command = new SaveConsolidationGroupCommand
        {
            Name = new Optional<string?>("Full"),
            GroupCurrency = new Optional<string?>("EUR"),
            TranslationReserveCode = new Optional<string?>("T"),
            ConsolidationDifferenceCode = new Optional<string?>("D"),
            EquityMethodResultCode = new Optional<string?>("R"),
            EquityMethodReserveCode = new Optional<string?>("V"),
            EliminationDifferencePolicy = new Optional<string?>("post_to_difference_account"),
            GoodwillMethod = new Optional<string?>("straight_line"),
            GoodwillAmortisationYears = new Optional<int?>(10),
            RequireAccountMapping = new Optional<bool?>(true),
            DeferredTaxOnUnrealisedProfit = new Optional<bool?>(true),
            UnrealisedProfitTaxRate = new Optional<decimal?>(24m),
            FairValueFirstYearRule = new Optional<string?>("full_year"),
            NegativeGoodwillTreatment = new Optional<string?>("immediate_income"),
            GoodwillTranslation = new Optional<string?>("closing"),
            IsActive = new Optional<bool?>(false),
            Notes = new Optional<string?>("N"),
            SyntheticAccounts = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["goodwill"] = "GW9", ["unknown"] = "X" }),
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        Assert.Equal(("T", "D", "R", "V", "post_to_difference_account", "straight_line", 10, true, true, "24.0000"), (dto.TranslationReserveCode, dto.ConsolidationDifferenceCode, dto.EquityMethodResultCode, dto.EquityMethodReserveCode, dto.EliminationDifferencePolicy, dto.GoodwillMethod, dto.GoodwillAmortisationYears, dto.RequireAccountMapping, dto.DeferredTaxOnUnrealisedProfit, dto.UnrealisedProfitTaxRate));
        Assert.Equal(("full_year", "immediate_income", "closing", false, "N"), (dto.FairValueFirstYearRule, dto.NegativeGoodwillTreatment, dto.GoodwillTranslation, dto.IsActive, dto.Notes));
        Assert.Equal("GW9", dto.SyntheticAccounts["goodwill"]);
        Assert.False(dto.SyntheticAccounts.ContainsKey("unknown"));
    }

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatWereSent()
    {
        var group = _harness.AddGroup("Old", "EUR");
        group.SetGoodwillAmortisationYears(5);
        group.SetUnrealisedProfitTax(deferredTax: true, taxRate: 10m);
        group.Annotate("keep");
        group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal) { ["goodwill"] = "GW1" });

        var dto = await Handler().Handle(new SaveConsolidationGroupCommand(group.Id) { Name = new Optional<string?>("New") }, CancellationToken.None);

        Assert.Empty(_harness.Groups.Added);
        Assert.Equal(("New", "EUR", 5, true, "10.0000", "keep", "GW1"), (dto.Name, dto.GroupCurrency, dto.GoodwillAmortisationYears, dto.DeferredTaxOnUnrealisedProfit, dto.UnrealisedProfitTaxRate, dto.Notes, dto.SyntheticAccounts["goodwill"]));
    }

    [Fact]
    public async Task Handle_ClearsTheYearsTheRateTheNotesAndAnOverrideWhenSentAsNull()
    {
        var group = _harness.AddGroup();
        group.SetGoodwillAmortisationYears(5);
        group.SetUnrealisedProfitTax(deferredTax: false, taxRate: 10m);
        group.Annotate("note");
        group.OverrideSyntheticAccounts(new Dictionary<string, string?>(StringComparer.Ordinal) { ["goodwill"] = "GW1" });

        var dto = await Handler().Handle(
            new SaveConsolidationGroupCommand(group.Id)
            {
                GoodwillAmortisationYears = new Optional<int?>(value: null),
                UnrealisedProfitTaxRate = new Optional<decimal?>(value: null),
                Notes = new Optional<string?>(value: null),
                GroupCurrency = new Optional<string?>("usd"),
                SyntheticAccounts = new Optional<IReadOnlyDictionary<string, string?>?>(new Dictionary<string, string?>(StringComparer.Ordinal) { ["goodwill"] = " " }),
            },
            CancellationToken.None);

        Assert.Equal((null, null, null, "USD", "CONS-GW"), (dto.GoodwillAmortisationYears, dto.UnrealisedProfitTaxRate, dto.Notes, dto.GroupCurrency, dto.SyntheticAccounts["goodwill"]));
    }

    [Fact]
    public async Task Handle_ListsTheMembersOfAChangedGroup()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddMember(group, _harness.Parent);

        var dto = await Handler().Handle(new SaveConsolidationGroupCommand(group.Id), CancellationToken.None);

        Assert.Equal("Acme", Assert.Single(dto.Members!).Name);
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new SaveConsolidationGroupCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private SaveConsolidationGroupCommandHandler Handler() => new(_harness.Store, _harness.Groups);
}
