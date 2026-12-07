// <copyright file="DeleteConsolidationAccountMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteConsolidationAccountMappingCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheMapping()
    {
        var group = _harness.AddGroup();
        var mapping = _harness.AddAccountMapping(group, _harness.Parent);
        var kept = _harness.AddAccountMapping(group, _harness.Parent, "2000");

        var result = await Handler().Handle(new DeleteConsolidationAccountMappingCommand(mapping.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal([kept], _harness.AccountMappings.Items);
    }

    [Fact]
    public async Task Handle_AnUnknownMappingIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteConsolidationAccountMappingCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.AccountMappingNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteConsolidationAccountMappingCommandHandler Handler() => new(_harness.AccountMappings);
}
