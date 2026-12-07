// <copyright file="ConsolidationRelationEraserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationRelationEraserTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task RemoveAsync_RemovesTheRelationAndItsMappingsOnly()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        var other = _harness.AddRelation(group, _harness.Parent, _harness.Outsider);
        _ = _harness.AddRelationMapping(relation);
        var kept = _harness.AddRelationMapping(other);

        await _harness.RelationEraser.RemoveAsync(relation, CancellationToken.None);

        Assert.Equal([other], _harness.Relations.Items);
        Assert.Equal([kept], _harness.RelationMappings.Items);
    }

    [Fact]
    public async Task RemoveOfGroupAsync_RemovesEveryRelationOfTheGroup()
    {
        var group = _harness.AddGroup();
        var otherGroup = _harness.AddGroup("Other");
        var first = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelation(group, _harness.Subsidiary, _harness.Outsider);
        var kept = _harness.AddRelation(otherGroup, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelationMapping(first);
        var keptMapping = _harness.AddRelationMapping(kept);

        await _harness.RelationEraser.RemoveOfGroupAsync(group.Id, CancellationToken.None);

        Assert.Equal([kept], _harness.Relations.Items);
        Assert.Equal([keptMapping], _harness.RelationMappings.Items);
    }

    [Fact]
    public async Task RemoveOfMemberAsync_RemovesTheRelationsInWhichTheCompanyTakesPart()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddRelation(group, _harness.Subsidiary, _harness.Parent);
        _ = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        var kept = _harness.AddRelation(group, _harness.Parent, _harness.Outsider);
        var otherGroup = _harness.AddGroup("Other");
        var keptOther = _harness.AddRelation(otherGroup, _harness.Parent, _harness.Subsidiary);

        await _harness.RelationEraser.RemoveOfMemberAsync(group.Id, _harness.Subsidiary.Id, CancellationToken.None);

        Assert.Equal([kept, keptOther], _harness.Relations.Items);
    }
}
