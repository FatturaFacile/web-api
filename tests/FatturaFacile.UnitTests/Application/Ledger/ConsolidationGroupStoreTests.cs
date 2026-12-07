// <copyright file="ConsolidationGroupStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationGroupStoreTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task GetAsync_ReturnsTheGroupOrFailsWith404()
    {
        var group = _harness.AddGroup();

        Assert.Same(group, await _harness.Store.GetAsync(group.Id, CancellationToken.None));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.GetAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task GetMemberAsync_ReturnsTheMemberOfTheGroupOrFailsWith404()
    {
        var group = _harness.AddGroup();
        var other = _harness.AddGroup("Other");
        var member = _harness.AddMember(group, _harness.Subsidiary);

        Assert.Same(member, await _harness.Store.GetMemberAsync(group.Id, member.Id, CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.GetMemberAsync(group.Id, Guid.NewGuid(), CancellationToken.None));
        var foreign = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.GetMemberAsync(other.Id, member.Id, CancellationToken.None));
        Assert.Equal(ConsolidationErrors.MemberNotFound, unknown.Code);
        Assert.Equal(ConsolidationErrors.MemberNotFound, foreign.Code);
    }

    [Fact]
    public async Task GetRelationAsync_ReturnsTheRelationOrFailsWith404()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);

        Assert.Same(relation, await _harness.Store.GetRelationAsync(relation.Id, CancellationToken.None));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Store.GetRelationAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal(ConsolidationErrors.RelationNotFound, error.Code);
    }

    [Fact]
    public async Task MembersAsync_PutsTheParentFirst()
    {
        var group = _harness.AddGroup();
        var child = _harness.AddMember(group, _harness.Subsidiary, 60m);
        var parent = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddMember(_harness.AddGroup("Other"), _harness.Outsider);

        var members = await _harness.Store.MembersAsync(group.Id, CancellationToken.None);

        Assert.Equal([parent.Id, child.Id], members.Select(m => m.Id));
    }

    [Fact]
    public async Task PresentAsync_ShowsTheMembersWithTheirNamesAndNoRelationsUnlessAsked()
    {
        var group = _harness.AddGroup();
        _ = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddMember(group, _harness.Subsidiary, 60m, "equity");
        _ = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);

        var dto = await _harness.Store.PresentAsync(group, withRelations: false, CancellationToken.None);

        Assert.Equal(["Acme", "Subsidiary"], dto.Members!.Select(m => m.Name));
        Assert.Null(dto.Relations);
    }

    [Fact]
    public async Task PresentAsync_ShowsTheRelationsWithTheirMappingsWhenAsked()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        var empty = _harness.AddRelation(group, _harness.Subsidiary, _harness.Parent);
        _ = _harness.AddRelationMapping(relation);
        _ = _harness.AddRelationMapping(relation, "revenue_cost");

        var dto = await _harness.Store.PresentAsync(group, withRelations: true, CancellationToken.None);

        Assert.Empty(dto.Members!);
        Assert.Equal(2, dto.Relations!.Count);
        Assert.Equal(2, dto.Relations.Single(r => r.Id == relation.Id).Mappings!.Count);
        Assert.Empty(dto.Relations.Single(r => r.Id == empty.Id).Mappings!);
    }

    [Fact]
    public async Task PresentAsync_LeavesTheNameEmptyForAnUnknownTenant()
    {
        var group = _harness.AddGroup();
        _harness.Members.Items.Add(new FatturaFacile.Domain.Ledger.ConsolidationMember(group.Id, Guid.NewGuid(), 10m, "full"));

        var dto = await _harness.Store.PresentAsync(group, withRelations: false, CancellationToken.None);

        Assert.Null(Assert.Single(dto.Members!).Name);
    }

    [Fact]
    public async Task PresentAsync_RejectsANullGroup() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.PresentAsync(null!, withRelations: false, CancellationToken.None));

    [Fact]
    public async Task PresentManyAsync_ShowsEachGroupWithItsOwnMembers()
    {
        var first = _harness.AddGroup("A");
        var second = _harness.AddGroup("B");
        var third = _harness.AddGroup("C");
        _ = _harness.AddMember(first, _harness.Subsidiary, 60m);
        _ = _harness.AddMember(first, _harness.Parent);
        _ = _harness.AddMember(second, _harness.Subsidiary);

        var dtos = await _harness.Store.PresentManyAsync([first, second, third], CancellationToken.None);

        Assert.Equal(["A", "B", "C"], dtos.Select(d => d.Name));
        Assert.Equal(["Acme", "Subsidiary"], dtos[0].Members!.Select(m => m.Name));
        Assert.Equal(["Subsidiary"], dtos[1].Members!.Select(m => m.Name));
        Assert.Empty(dtos[2].Members!);
        Assert.All(dtos, d => Assert.Null(d.Relations));
    }

    [Fact]
    public async Task PresentManyAsync_RejectsANullList() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.PresentManyAsync(null!, CancellationToken.None));

    [Fact]
    public async Task PresentRelationAsync_ShowsTheRelationWithItsMappings()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelationMapping(relation);

        var dto = await _harness.Store.PresentRelationAsync(relation, CancellationToken.None);

        Assert.Equal(relation.Id, dto.Id);
        Assert.Single(dto.Mappings!);
    }

    [Fact]
    public async Task PresentRelationAsync_RejectsANullRelation() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Store.PresentRelationAsync(null!, CancellationToken.None));
}
