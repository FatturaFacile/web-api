// <copyright file="RemoveConsolidationMemberCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RemoveConsolidationMemberCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheMemberWithItsMappingsRelationsAndAcquisitions()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddMember(group, _harness.Parent);
        var member = _harness.AddMember(group, _harness.Subsidiary, 60m);
        _ = _harness.AddAccountMapping(group, _harness.Subsidiary);
        var keptMapping = _harness.AddAccountMapping(group, _harness.Parent);
        _ = _harness.AddRelationMapping(_harness.AddRelation(group, _harness.Parent, _harness.Subsidiary));
        var keptRelation = _harness.AddRelation(group, _harness.Parent, _harness.Outsider);
        var acquisition = _harness.AddAcquisition(group, _harness.Subsidiary);
        _ = _harness.AddAdjustment(acquisition);
        _ = _harness.AddImpairment(acquisition);
        var keptAcquisition = _harness.AddAcquisition(group, _harness.Parent);

        var result = await Handler().Handle(new RemoveConsolidationMemberCommand(group.Id, member.Id), CancellationToken.None);

        Assert.True(result);
        Assert.DoesNotContain(member, _harness.Members.Items);
        Assert.Single(_harness.Members.Items);
        Assert.Equal(keptMapping, Assert.Single(_harness.AccountMappings.Items));
        Assert.Equal(keptRelation, Assert.Single(_harness.Relations.Items));
        Assert.Empty(_harness.RelationMappings.Items);
        Assert.Equal(keptAcquisition, Assert.Single(_harness.Acquisitions.Items));
        Assert.Empty(_harness.Adjustments.Items);
        Assert.Empty(_harness.Impairments.Items);
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupOrTheMemberDoesNotExist()
    {
        var group = _harness.AddGroup();

        var noGroup = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new RemoveConsolidationMemberCommand(Guid.NewGuid(), Guid.NewGuid()), CancellationToken.None));
        var noMember = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new RemoveConsolidationMemberCommand(group.Id, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, noGroup.Code);
        Assert.Equal(ConsolidationErrors.MemberNotFound, noMember.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private RemoveConsolidationMemberCommandHandler Handler() =>
        new(_harness.Store, _harness.Members, _harness.AccountMappings, _harness.RelationEraser, _harness.AcquisitionEraser);
}
