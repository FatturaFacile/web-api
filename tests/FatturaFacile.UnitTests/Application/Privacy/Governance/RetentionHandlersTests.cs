// <copyright file="RetentionHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Privacy.Governance;

public sealed class RetentionHandlersTests
{
    private readonly PrivacyGovernanceHarness _h = new();

    [Fact]
    public async Task Update_ChangesAnUnlockedRule()
    {
        var rule = _h.AddRule();

        var dto = await Update().Handle(
            new UpdateRetentionRuleCommand
            {
                Id = rule.Id,
                RetentionDays = Opt.I(100),
                ActionOnExpiry = Opt.S(RetentionExpiryActions.HardDelete),
                IsEnabled = Opt.B(value: false),
                LegalBasisNote = Opt.S(null),
            },
            CancellationToken.None);

        Assert.Equal((100, RetentionExpiryActions.HardDelete, false, null), (dto.RetentionDays, dto.ActionOnExpiry, dto.IsEnabled, dto.LegalBasisNote));
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Update_NullValuesAreIgnored_AndAMissingNoteIsKept()
    {
        var rule = _h.AddRule();

        var dto = await Update().Handle(new UpdateRetentionRuleCommand { Id = rule.Id, RetentionDays = Opt.I(null), ActionOnExpiry = Opt.S(null), IsEnabled = Opt.B(null) }, CancellationToken.None);

        Assert.Equal((730, RetentionExpiryActions.CryptographicAnonymize, true, "note"), (dto.RetentionDays, dto.ActionOnExpiry, dto.IsEnabled, dto.LegalBasisNote));
    }

    [Fact]
    public async Task Update_ALockedRule_RefusesAPeriodOrActionEvenWhenUnchanged_ButTakesTheFlagAndNote()
    {
        var rule = _h.AddRule("MOD_026_INVOICES", locked: true, action: RetentionExpiryActions.ArchiveLock);

        var days = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Update().Handle(new UpdateRetentionRuleCommand { Id = rule.Id, RetentionDays = Opt.I(730) }, CancellationToken.None));
        await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Update().Handle(new UpdateRetentionRuleCommand { Id = rule.Id, ActionOnExpiry = Opt.S(RetentionExpiryActions.ArchiveLock) }, CancellationToken.None));
        var dto = await Update().Handle(new UpdateRetentionRuleCommand { Id = rule.Id, IsEnabled = Opt.B(value: false), LegalBasisNote = Opt.S("kept") }, CancellationToken.None);

        Assert.Equal("retention_rule_locked", days.Code);
        Assert.False(dto.IsEnabled);
        Assert.Equal("kept", dto.LegalBasisNote);
    }

    [Fact]
    public async Task Update_UnknownRuleOrNullRequest_Fails()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Update().Handle(new UpdateRetentionRuleCommand { Id = Guid.NewGuid() }, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Update().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void UpdateValidator_ChecksTheRanges()
    {
        var validator = new UpdateRetentionRuleCommandValidator();

        Assert.True(validator.Validate(new UpdateRetentionRuleCommand { Id = Guid.NewGuid() }).IsValid);
        Assert.True(validator.Validate(new UpdateRetentionRuleCommand { Id = Guid.NewGuid(), RetentionDays = Opt.I(36_500), ActionOnExpiry = Opt.S(RetentionExpiryActions.HardDelete), LegalBasisNote = Opt.S(new string('n', 500)) }).IsValid);
        Assert.Equal(["action_on_expiry", "legal_basis_note", "retention_days"], Fields(validator.Validate(new UpdateRetentionRuleCommand { Id = Guid.NewGuid(), RetentionDays = Opt.I(0), ActionOnExpiry = Opt.S("explode"), LegalBasisNote = Opt.S(new string('n', 501)) })));
        Assert.Equal(["retention_days"], Fields(validator.Validate(new UpdateRetentionRuleCommand { Id = Guid.NewGuid(), RetentionDays = Opt.I(36_501) })));
    }

    [Fact]
    public async Task Run_CountsTheLockedRules_AndPurgesTheOthers()
    {
        _ = _h.AddRule("MOD_A_INVOICES", locked: true, action: RetentionExpiryActions.ArchiveLock);
        _ = _h.AddRule("MOD_B_ARCHIVE", action: RetentionExpiryActions.ArchiveLock);
        _ = _h.AddRule("MOD_C_LEADS", action: RetentionExpiryActions.CryptographicAnonymize);
        _ = _h.AddRule("MOD_D_TICKETS", action: RetentionExpiryActions.HardDelete);
        _ = _h.AddRule("MOD_E_OFF", enabled: false);
        _ = _h.Targets.Setup(t => t.CountRowsAsync("crm_leads", It.IsAny<CancellationToken>())).ReturnsAsync(4);
        _ = _h.Targets.Setup(t => t.PurgeExpiredAsync(It.Is<DataRetentionRule>(r => r.ModuleCode == "MOD_C_LEADS"), PrivacyGovernanceHarness.Now.AddDays(-730), false, It.IsAny<CancellationToken>())).ReturnsAsync(new RetentionTargetOutcome(5, 3));
        _ = _h.Targets.Setup(t => t.PurgeExpiredAsync(It.Is<DataRetentionRule>(r => r.ModuleCode == "MOD_D_TICKETS"), It.IsAny<DateTime>(), false, It.IsAny<CancellationToken>())).ReturnsAsync(new RetentionTargetOutcome(2, 2));

        var dto = await Run().Handle(new RunRetentionPurgeCommand(DryRun: false), CancellationToken.None);

        Assert.False(dto.DryRun);
        Assert.Equal((15, 2, 3, 8), (dto.EvaluatedCount, dto.PurgedCount, dto.AnonymizedCount, dto.StatutorySkippedCount));
        Assert.Equal(["MOD_A_INVOICES", "MOD_B_ARCHIVE", "MOD_C_LEADS", "MOD_D_TICKETS"], dto.Details.Select(d => d.ModuleCode));
        Assert.Equal(new RetentionRunDetail("MOD_C_LEADS", 5, 3, 0), dto.Details[2]);
        Assert.Single(_h.Runs.Added);
        _h.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Run_WithoutRules_LogsAnEmptyRun()
    {
        var dto = await Run().Handle(new RunRetentionPurgeCommand(DryRun: true), CancellationToken.None);

        Assert.True(dto.DryRun);
        Assert.Equal(0, dto.EvaluatedCount);
        Assert.Empty(dto.Details);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Run().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Runs_AreListedNewestFirst()
    {
        _h.Runs.Items.Add(new RetentionRunLog(PrivacyGovernanceHarness.Now.AddDays(-1), dryRun: false));
        _h.Runs.Items.Add(new RetentionRunLog(PrivacyGovernanceHarness.Now, dryRun: true));
        var handler = new ListRetentionRunsQueryHandler(_h.Runs, _h.Grid, _h.Mapper);

        var result = await handler.Handle(new ListRetentionRunsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal([true, false], result.Page!.Items.Select(r => r.DryRun));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_ReturnsTheRulesByModuleAndTheTenLatestRuns()
    {
        _ = _h.AddRule("MOD_B");
        _ = _h.AddRule("MOD_A");
        for (var i = 0; i < 12; i++)
        {
            _h.Runs.Items.Add(new RetentionRunLog(PrivacyGovernanceHarness.Now.AddMinutes(i), dryRun: false));
        }

        var handler = new ListRetentionRulesQueryHandler(_h.Rules, _h.Runs, _h.Mapper);

        var overview = await handler.Handle(new ListRetentionRulesQuery(), CancellationToken.None);

        Assert.Equal(["MOD_A", "MOD_B"], overview.Rules.Select(r => r.ModuleCode));
        Assert.Equal(10, overview.RecentRuns.Count);
        Assert.Equal(PrivacyGovernanceHarness.Now.AddMinutes(11), overview.RecentRuns[0].StartedAt);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static string[] Fields(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private RunRetentionPurgeCommandHandler Run() => new(_h.Rules, _h.Runs, _h.Targets.Object, _h.Clock.Object, _h.UnitOfWork.Object, _h.Mapper);

    private UpdateRetentionRuleCommandHandler Update() => new(_h.Rules, _h.UnitOfWork.Object, _h.Mapper);
}
