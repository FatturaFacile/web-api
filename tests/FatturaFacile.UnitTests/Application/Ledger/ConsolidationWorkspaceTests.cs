// <copyright file="ConsolidationWorkspaceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationWorkspaceTests
{
    private readonly ConsolidationGroup _group = ConsolidationEngineFixtures.Group();
    private readonly Guid _tenant = Guid.NewGuid();
    private readonly Guid _account = Guid.NewGuid();
    private readonly Guid _runId = Guid.NewGuid();

    [Fact]
    public void Constructor_RejectsNullInputs() =>
        Assert.Throws<ArgumentNullException>(() => new ConsolidationWorkspace(_runId, null!));

    [Fact]
    public void Constructor_KeepsTheRunAndTheInputs()
    {
        var inputs = Inputs();

        var workspace = new ConsolidationWorkspace(_runId, inputs);

        Assert.Equal(_runId, workspace.RunId);
        Assert.Same(inputs, workspace.Inputs);
        Assert.Empty(workspace.Balances);
        Assert.Empty(workspace.Adjustments);
        Assert.Empty(workspace.Warnings);
    }

    [Fact]
    public void AddBalance_StoresTheBalanceAndMakesItAvailable()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());
        var balance = Balance(_tenant, _account, 125m);

        workspace.AddBalance(balance);

        Assert.Same(balance, Assert.Single(workspace.Balances));
        Assert.Same(balance, workspace.BalanceOf(_tenant, _account));
        Assert.Equal(125m, workspace.ContributionOf(_tenant, _account));
    }

    [Fact]
    public void AddBalance_RejectsANullBalance() =>
        Assert.Throws<ArgumentNullException>(() => new ConsolidationWorkspace(_runId, Inputs()).AddBalance(null!));

    [Fact]
    public void BalanceOf_IsNullForAnotherTenantOrAccount()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());
        workspace.AddBalance(Balance(_tenant, _account, 10m));

        Assert.Null(workspace.BalanceOf(Guid.NewGuid(), _account));
        Assert.Null(workspace.BalanceOf(_tenant, Guid.NewGuid()));
        Assert.Equal(0m, workspace.ContributionOf(_tenant, Guid.NewGuid()));
    }

    [Fact]
    public void MemberOf_FindsTheMemberAndNameOfFallsBackToTheTenant()
    {
        var inputs = Inputs();
        var workspace = new ConsolidationWorkspace(_runId, inputs);
        var stranger = Guid.NewGuid();

        Assert.Same(inputs.Members[0], workspace.MemberOf(_tenant));
        Assert.Null(workspace.MemberOf(stranger));
        Assert.Equal("Alpha", workspace.NameOf(_tenant));
        Assert.Equal(stranger.ToString(), workspace.NameOf(stranger));
    }

    [Fact]
    public void Warn_CollectsTheMessages()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());

        workspace.Warn("first");
        workspace.Warn("second");

        Assert.Equal(["first", "second"], workspace.Warnings);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Warn_RejectsABlankMessage(string? message) =>
        Assert.ThrowsAny<ArgumentException>(() => new ConsolidationWorkspace(_runId, Inputs()).Warn(message!));

    [Fact]
    public void Post_WritesTheAdjustmentWithItsRoundedLines()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());
        var relation = Guid.NewGuid();

        var posted = workspace.Post(
            ConsolidationVocabulary.AdjustmentDividend,
            relation,
            _tenant,
            "Elimination",
            [
                new AdjustmentLineSpec(_tenant, "1000", "Cash", "asset", 100.00004m),
                new AdjustmentLineSpec(null, "2000", "Payable", "liability", -60.5m),
                new AdjustmentLineSpec(null, "3000", "Capital", "equity", -39.5m),
            ]);

        Assert.NotNull(posted);
        Assert.Same(posted, Assert.Single(workspace.Adjustments));
        Assert.Equal(_runId, posted.Adjustment.RunId);
        Assert.Equal(ConsolidationVocabulary.AdjustmentDividend, posted.Adjustment.AdjustmentType);
        Assert.Equal(relation, posted.Adjustment.RelationId);
        Assert.Equal(_tenant, posted.Adjustment.MemberTenantId);
        Assert.Equal("Elimination", posted.Adjustment.Description);
        Assert.Equal(100m, posted.Adjustment.Amount);
        Assert.Equal([1, 2, 3], posted.Lines.Select(l => l.LineNumber));
        Assert.Equal([100m, 0m, 0m], posted.Lines.Select(l => l.Debit));
        Assert.Equal([0m, 60.5m, 39.5m], posted.Lines.Select(l => l.Credit));
        Assert.All(posted.Lines, l => Assert.Equal(posted.Adjustment.Id, l.AdjustmentId));
        Assert.Equal(_tenant, posted.Lines[0].EntityTenantId);
        Assert.Null(posted.Lines[1].EntityTenantId);
    }

    [Fact]
    public void Post_DropsTheZeroLinesAndRenumbersTheOthers()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());

        var posted = workspace.Post(
            ConsolidationVocabulary.AdjustmentDividend,
            relationId: null,
            memberTenantId: null,
            "Elimination",
            [
                new AdjustmentLineSpec(null, "1000", "Cash", "asset", 0.00004m),
                new AdjustmentLineSpec(null, "2000", "Payable", "liability", 25m),
                new AdjustmentLineSpec(null, "3000", "Capital", "equity", -25m),
            ]);

        Assert.NotNull(posted);
        Assert.Equal(["2000", "3000"], posted.Lines.Select(l => l.AccountCode));
        Assert.Equal([1, 2], posted.Lines.Select(l => l.LineNumber));
    }

    [Fact]
    public void Post_WritesNothingWhenEveryLineIsZero()
    {
        var workspace = new ConsolidationWorkspace(_runId, Inputs());

        var posted = workspace.Post(
            ConsolidationVocabulary.AdjustmentDividend,
            relationId: null,
            memberTenantId: null,
            "Elimination",
            [new AdjustmentLineSpec(null, "1000", "Cash", "asset", 0m)]);

        Assert.Null(posted);
        Assert.Empty(workspace.Adjustments);
    }

    [Fact]
    public void Post_RejectsNullLines() =>
        Assert.Throws<ArgumentNullException>(() => new ConsolidationWorkspace(_runId, Inputs()).Post(ConsolidationVocabulary.AdjustmentDividend, relationId: null, memberTenantId: null, "Elimination", null!));

    private ConsolidationInputs Inputs() =>
        ConsolidationEngineFixtures.Inputs(_group, [ConsolidationEngineFixtures.Input(ConsolidationEngineFixtures.Member(_group, _tenant), "Alpha", "EUR", [])]);

    private ConsolidationRunBalance Balance(Guid tenantId, Guid accountId, decimal net) =>
        new(_runId, tenantId, accountId, "1000", "Cash", "asset", ConsolidationVocabulary.MethodFull, 100m, "EUR", net, ConsolidationVocabulary.RateNone, 1m, net, 100m);
}
