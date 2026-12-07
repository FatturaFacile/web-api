// <copyright file="VerifyConsolidationRunQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VerifyConsolidationRunQueryHandlerTests
{
    private readonly ConsolidationRunFixtures _fixtures = new();
    private readonly ConsolidationGroup _group;

    public VerifyConsolidationRunQueryHandlerTests()
    {
        _group = Harness.AddGroup();
        _ = Harness.AddMember(_group, Harness.Parent);
    }

    private ConsolidationHarness Harness => _fixtures.Harness;

    [Fact]
    public async Task Handle_IsValidWhenTheInputsAreUnchangedAndTheRunBalances()
    {
        var run = await AddRunAsync(fingerprint: null);
        _ = Harness.AddRunBalance(run, Harness.Parent, "1000", "asset", 5m);
        _ = Harness.AddRunBalance(run, Harness.Parent, "3000", "equity", -5m);

        var dto = await Handler().Handle(new VerifyConsolidationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal((run.Id, true, false, true, true), (dto.RunId, dto.IsValid, dto.IsLocked, dto.InputsUnchanged, dto.IsBalanced));
        Assert.Equal(dto.StoredFingerprint, dto.CurrentFingerprint);
        Assert.Empty(dto.Issues);
    }

    [Fact]
    public async Task Handle_ReportsChangedInputs()
    {
        var run = await AddRunAsync("stale");

        var dto = await Handler().Handle(new VerifyConsolidationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal((false, false, true), (dto.IsValid, dto.InputsUnchanged, dto.IsBalanced));
        Assert.Equal("stale", dto.StoredFingerprint);
        Assert.NotEqual("stale", dto.CurrentFingerprint);
        Assert.Equal([VerifyConsolidationRunQueryHandler.InputsChanged], dto.Issues);
    }

    [Fact]
    public async Task Handle_ReportsAnUnbalancedRunAndALockedOne()
    {
        var run = await AddRunAsync(fingerprint: null);
        _ = Harness.AddRunBalance(run, Harness.Parent, "1000", "asset", 5m);
        run.Lock(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), Harness.UserId);

        var dto = await Handler().Handle(new VerifyConsolidationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal((false, true, true, false), (dto.IsValid, dto.IsLocked, dto.InputsUnchanged, dto.IsBalanced));
        Assert.Equal([VerifyConsolidationRunQueryHandler.Unbalanced], dto.Issues);
    }

    [Fact]
    public async Task Handle_ReportsBothIssues()
    {
        var run = await AddRunAsync("stale");
        _ = Harness.AddRunBalance(run, Harness.Parent, "1000", "asset", 5m);

        var dto = await Handler().Handle(new VerifyConsolidationRunQuery(run.Id), CancellationToken.None);

        Assert.Equal([VerifyConsolidationRunQueryHandler.InputsChanged, VerifyConsolidationRunQueryHandler.Unbalanced], dto.Issues);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownRun() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new VerifyConsolidationRunQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private async Task<ConsolidationRun> AddRunAsync(string? fingerprint)
    {
        var inputs = await _fixtures.Loader.LoadAsync(_group, _fixtures.Period.Id, CancellationToken.None);
        var run = new ConsolidationRun(_group.Id, _fixtures.Period.Id, inputs.YearStart, inputs.PeriodStart, inputs.PeriodEnd, 1, "EUR", fingerprint ?? ConsolidationFingerprint.Compute(inputs));
        Harness.Runs.Items.Add(run);
        return run;
    }

    private VerifyConsolidationRunQueryHandler Handler() => new(Harness.RunStore, Harness.Store, _fixtures.Loader);
}
