// <copyright file="DeleteIntragroupTransactionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteIntragroupTransactionCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesOnlyTheTransaction()
    {
        var group = _harness.AddGroup();
        var gone = _harness.AddTransaction(group, _harness.Parent, _harness.Subsidiary);
        var kept = _harness.AddTransaction(group, _harness.Subsidiary, _harness.Parent);

        var result = await Handler().Handle(new DeleteIntragroupTransactionCommand(gone.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept, Assert.Single(_harness.Transactions.Items));
    }

    [Fact]
    public async Task Handle_AMissingTransactionIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteIntragroupTransactionCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.TransactionNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteIntragroupTransactionCommandHandler Handler() => new(_harness.Transactions);
}
