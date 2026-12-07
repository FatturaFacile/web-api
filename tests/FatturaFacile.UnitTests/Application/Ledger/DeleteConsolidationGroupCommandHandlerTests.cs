// <copyright file="DeleteConsolidationGroupCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteConsolidationGroupCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheGroupWithEverythingItOwnsAndNothingElse()
    {
        var group = _harness.AddGroup("Gone");
        var other = _harness.AddGroup("Kept");
        _ = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddMember(other, _harness.Parent);
        _ = _harness.AddAccountMapping(group, _harness.Parent);
        _ = _harness.AddAccountMapping(other, _harness.Parent);
        _ = _harness.AddRelationMapping(_harness.AddRelation(group, _harness.Parent, _harness.Subsidiary));
        _ = _harness.AddRelationMapping(_harness.AddRelation(other, _harness.Parent, _harness.Subsidiary));
        var acquisition = _harness.AddAcquisition(group, _harness.Subsidiary);
        _ = _harness.AddAdjustment(acquisition);
        _ = _harness.AddImpairment(acquisition);
        var keptAcquisition = _harness.AddAcquisition(other, _harness.Subsidiary);
        _ = _harness.AddAdjustment(keptAcquisition);
        _ = _harness.AddImpairment(keptAcquisition);
        var run = _harness.AddRun(group);
        _ = _harness.AddRunBalance(run, _harness.Parent, "1000", "asset", 5m);
        _ = _harness.AddRunAdjustment(run);
        var keptRun = _harness.AddRun(other);
        _ = _harness.AddRunBalance(keptRun, _harness.Parent, "1000", "asset", 5m);
        _ = _harness.AddRunAdjustment(keptRun);
        _ = _harness.AddDividend(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddDividend(other, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddTransaction(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddTransaction(other, _harness.Parent, _harness.Subsidiary);

        var result = await Handler().Handle(new DeleteConsolidationGroupCommand(group.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(other, Assert.Single(_harness.Groups.Items));
        Assert.Equal(other.Id, Assert.Single(_harness.Members.Items).GroupId);
        Assert.Equal(other.Id, Assert.Single(_harness.AccountMappings.Items).GroupId);
        Assert.Equal(other.Id, Assert.Single(_harness.Relations.Items).GroupId);
        Assert.Single(_harness.RelationMappings.Items);
        Assert.Equal(keptAcquisition, Assert.Single(_harness.Acquisitions.Items));
        Assert.Single(_harness.Adjustments.Items);
        Assert.Single(_harness.Impairments.Items);
        Assert.Equal(keptRun, Assert.Single(_harness.Runs.Items));
        Assert.Equal(keptRun.Id, Assert.Single(_harness.RunBalances.Items).RunId);
        Assert.Equal(keptRun.Id, Assert.Single(_harness.RunAdjustments.Items).RunId);
        Assert.Equal(2, _harness.RunLines.Items.Count);
        Assert.All(_harness.RunLines.Items, line => Assert.Equal(keptRun.Id, line.RunId));
        Assert.Equal(other.Id, Assert.Single(_harness.Dividends.Items).GroupId);
        Assert.Equal(other.Id, Assert.Single(_harness.Transactions.Items).GroupId);
    }

    [Fact]
    public async Task Handle_RefusesAGroupThatHasALockedRunAndRemovesNothing()
    {
        var group = _harness.AddGroup("Frozen");
        _ = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddRun(group);
        _ = _harness.AddRun(group, version: 2, locked: true);

        var error = await Assert.ThrowsAsync<ConflictException>(() => Handler().Handle(new DeleteConsolidationGroupCommand(group.Id), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupHasLockedRun, error.Code);
        Assert.Single(_harness.Groups.Items);
        Assert.Single(_harness.Members.Items);
        Assert.Equal(2, _harness.Runs.Items.Count);
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteConsolidationGroupCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteConsolidationGroupCommandHandler Handler() =>
        new(_harness.Store, _harness.Groups, _harness.Members, _harness.AccountMappings, _harness.RelationEraser, _harness.AcquisitionEraser, _harness.RunEraser, _harness.Dividends, _harness.Transactions);
}
