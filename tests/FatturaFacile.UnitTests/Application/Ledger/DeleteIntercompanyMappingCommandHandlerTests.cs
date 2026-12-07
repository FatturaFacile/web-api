// <copyright file="DeleteIntercompanyMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteIntercompanyMappingCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheMapping()
    {
        var relation = _harness.AddRelation(_harness.AddGroup(), _harness.Parent, _harness.Subsidiary);
        var mapping = _harness.AddRelationMapping(relation);
        var kept = _harness.AddRelationMapping(relation);

        var result = await Handler().Handle(new DeleteIntercompanyMappingCommand(mapping.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept, Assert.Single(_harness.RelationMappings.Items));
        Assert.Single(_harness.Relations.Items);
    }

    [Fact]
    public async Task Handle_FailsWhenTheMappingDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteIntercompanyMappingCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.IntercompanyMappingNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteIntercompanyMappingCommandHandler Handler() => new(_harness.RelationMappings);
}
