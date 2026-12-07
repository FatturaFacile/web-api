// <copyright file="DeleteConsolidationAcquisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DeleteConsolidationAcquisitionCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_RemovesTheAcquisitionWithItsAdjustmentsAndImpairments()
    {
        var group = _harness.AddGroup();
        var acquisition = _harness.AddAcquisition(group, _harness.Parent);
        var kept = _harness.AddAcquisition(group, _harness.Subsidiary);
        _ = _harness.AddAdjustment(acquisition);
        _ = _harness.AddImpairment(acquisition);
        var keptAdjustment = _harness.AddAdjustment(kept);

        var result = await Handler().Handle(new DeleteConsolidationAcquisitionCommand(acquisition.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal([kept], _harness.Acquisitions.Items);
        Assert.Equal([keptAdjustment], _harness.Adjustments.Items);
        Assert.Empty(_harness.Impairments.Items);
    }

    [Fact]
    public async Task Handle_AnUnknownAcquisitionIsNotFound()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new DeleteConsolidationAcquisitionCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(ConsolidationErrors.AcquisitionNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private DeleteConsolidationAcquisitionCommandHandler Handler() => new(_harness.AcquisitionStore, _harness.AcquisitionEraser);
}
