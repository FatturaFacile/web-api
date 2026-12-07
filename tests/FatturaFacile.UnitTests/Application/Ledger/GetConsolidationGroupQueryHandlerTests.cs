// <copyright file="GetConsolidationGroupQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetConsolidationGroupQueryHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_ReturnsTheGroupWithItsMembersAndRelationsWithMappings()
    {
        var group = _harness.AddGroup("Shown");
        _ = _harness.AddMember(group, _harness.Parent);
        _ = _harness.AddMember(group, _harness.Subsidiary, 80m, ConsolidationVocabulary.MethodProportional);
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelationMapping(relation, ConsolidationVocabulary.MappingRevenueCost);
        _ = _harness.AddRelation(_harness.AddGroup("Other"), _harness.Parent, _harness.Subsidiary);

        var dto = await Handler().Handle(new GetConsolidationGroupQuery(group.Id), CancellationToken.None);

        Assert.Equal("Shown", dto.Name);
        Assert.Equal(["Acme", "Subsidiary"], dto.Members!.Select(m => m.Name));
        var shown = Assert.Single(dto.Relations!);
        Assert.Equal("revenue_cost", Assert.Single(shown.Mappings!).MappingType);
    }

    [Fact]
    public async Task Handle_FailsWhenTheGroupDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new GetConsolidationGroupQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.GroupNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private GetConsolidationGroupQueryHandler Handler() => new(_harness.Store);
}
