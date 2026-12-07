// <copyright file="DeleteIntragroupDividendCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteIntragroupDividendCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesOnlyTheDividend()
    {
        var group = _harness.AddGroup();
        var gone = _harness.AddDividend(group, _harness.Parent, _harness.Subsidiary);
        var kept = _harness.AddDividend(group, _harness.Subsidiary, _harness.Parent);

        var result = await Handler().Handle(new DeleteIntragroupDividendCommand(gone.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal(kept, Assert.Single(_harness.Dividends.Items));
    }

    [Fact]
    public async Task Handle_AMissingDividendIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteIntragroupDividendCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.DividendNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteIntragroupDividendCommandHandler Handler() => new(_harness.Dividends);
}
