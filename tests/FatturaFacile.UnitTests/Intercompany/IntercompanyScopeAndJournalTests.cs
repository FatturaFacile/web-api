// <copyright file="IntercompanyScopeAndJournalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the scope validation and of the elimination journal.</summary>
public sealed class IntercompanyScopeAndJournalTests
{
    private readonly IntercompanyRunFixtures _f = new();

    [Fact]
    public async Task Scope_IsReady_WhenEveryEntityHasRatesAndBalances()
    {
        _f.Data.SetLedger(_f.Harness.Parent, "EUR", ConsolidationRunFixtures.Balance("1000", "asset", 10m));
        _f.Data.SetLedger(_f.Harness.Subsidiary, "CHF", ConsolidationRunFixtures.Balance("1000", "asset", 10m));
        AddRate("closing", 1.05m);
        AddRate("average", 1.04m);

        var result = await new GetIntercompanyRunScopeValidationQueryHandler(_f.Access, _f.Validator).Handle(new(_f.Run.Id), default);

        Assert.True(result.Ready);
        Assert.Equal(12, result.Checks.Count);
        Assert.Contains(result.Checks, c => string.Equals(c.Code, "rate_available", StringComparison.Ordinal) && string.Equals(c.Detail, "CHF/EUR", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Scope_ReportsAMissingRateAndAnEmptyLedger()
    {
        _f.Data.SetLedger(_f.Harness.Subsidiary, "CHF");

        var result = await new GetIntercompanyGroupScopeValidationQueryHandler(_f.Scope, _f.Validator).Handle(new(_f.Group.Id, _f.Data.Period.Id), default);

        Assert.False(result.Ready);
        Assert.Contains(result.Checks, c => string.Equals(c.Code, "rate_available", StringComparison.Ordinal) && !c.Passed && c.EntityTenantId == _f.Harness.Subsidiary.Id);
        Assert.Contains(result.Checks, c => string.Equals(c.Code, "trial_balance_ready", StringComparison.Ordinal) && !c.Passed);
    }

    [Fact]
    public async Task Scope_RefusesAPeriodThatIsNotOfTheParent()
    {
        var missing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _f.Validator.ValidateAsync(_f.Group, fiscalPeriodId: null, default));
        var unknown = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _f.Validator.ValidateAsync(_f.Group, Guid.NewGuid(), default));

        Assert.Equal(("period_invalid", "period_invalid"), (missing.Code, unknown.Code));
    }

    [Fact]
    public async Task Journal_ReplaysTheBalances_AndFilters()
    {
        _ = _f.Harness.AddRunBalance(_f.Run, _f.Harness.Parent, "4000", "revenue", -100m);
        _ = _f.Harness.AddRunAdjustment(_f.Run, 40m);
        _f.Manual.Items.Add(new IntercompanyManualAdjustment
        {
            RunId = _f.Run.Id,
            Reference = "ADJ-1",
            Reason = "Year end correction",
            Amount = 5m,
            Lines = /*lang=json,strict*/ """[{"EntityTenantId":null,"AccountCode":"4000","AccountName":"Revenue","AccountType":"revenue","Debit":5,"Credit":0}]""",
        });
        _f.Manual.Items.Add(new IntercompanyManualAdjustment { RunId = _f.Run.Id, Status = "void", Amount = 9m });

        var all = await ReadAsync(type: null, entity: null);
        var manual = await ReadAsync("manual", entity: null);
        var none = await ReadAsync(type: null, Guid.NewGuid());

        Assert.Equal(["dividend", "manual"], all.Entries.Select(e => e.EliminationType));
        Assert.Equal(("-100.0000", "-60.0000"), (all.Entries[0].Lines[0].PreEliminationAmount, all.Entries[0].Lines[0].PostEliminationAmount));
        Assert.Equal(("-60.0000", "-55.0000"), (manual.Entries[0].Lines[0].PreEliminationAmount, manual.Entries[0].Lines[0].PostEliminationAmount));
        Assert.Equal("ADJ-1", manual.Entries[0].Reference);
        Assert.Equal("40.0000", all.TotalsByType["dividend"]);
        Assert.Equal("5.0000", Assert.Single(manual.TotalsByType).Value);
        Assert.Empty(none.Entries);
    }

    private void AddRate(string type, decimal rate) =>
        _f.Data.PeriodRates.Items.Add(new IntercompanyPeriodRate { Currency = "CHF", GroupCurrency = "EUR", RateType = type, PeriodEnd = new DateOnly(2026, 1, 31), Rate = rate });

    private Task<IntercompanyEliminationLedgerDto> ReadAsync(string? type, Guid? entity) =>
        new GetIntercompanyEliminationLedgerQueryHandler(_f.Access, new IntercompanyJournalReader(_f.Harness.RunStore, _f.Harness.RunAdjustments, _f.Manual))
            .Handle(new(_f.Run.Id) { Type = type, EntityTenantId = entity }, default);
}
