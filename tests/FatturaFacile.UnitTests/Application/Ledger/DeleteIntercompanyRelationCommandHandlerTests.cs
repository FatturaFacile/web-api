// <copyright file="DeleteIntercompanyRelationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteIntercompanyRelationCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheRelationWithItsMappingsOnly()
    {
        var group = _harness.AddGroup();
        var relation = _harness.AddRelation(group, _harness.Parent, _harness.Subsidiary);
        _ = _harness.AddRelationMapping(relation);
        var kept = _harness.AddRelation(group, _harness.Parent, _harness.Outsider);
        _ = _harness.AddRelationMapping(kept);

        var result = await Handler().Handle(new DeleteIntercompanyRelationCommand(relation.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept, Assert.Single(_harness.Relations.Items));
        Assert.Equal(kept.Id, Assert.Single(_harness.RelationMappings.Items).RelationId);
    }

    [Fact]
    public async Task Handle_FailsWhenTheRelationDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteIntercompanyRelationCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.RelationNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteIntercompanyRelationCommandHandler Handler() => new(_harness.Store, _harness.RelationEraser);
}
