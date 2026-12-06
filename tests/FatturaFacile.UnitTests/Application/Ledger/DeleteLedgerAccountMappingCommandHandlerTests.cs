// <copyright file="DeleteLedgerAccountMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteLedgerAccountMappingCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAnUnknownMapping() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeleteLedgerAccountMappingCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_RemovesTheMapping()
    {
        var mapping = _harness.AddMapping(_harness.AddAccount("1000"));

        var deleted = await CreateHandler().Handle(new DeleteLedgerAccountMappingCommand(mapping.Id), CancellationToken.None);

        Assert.True(deleted);
        Assert.Empty(_harness.Mappings.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    private DeleteLedgerAccountMappingCommandHandler CreateHandler() => new(_harness.Mappings, _harness.UnitOfWork.Object);
}
