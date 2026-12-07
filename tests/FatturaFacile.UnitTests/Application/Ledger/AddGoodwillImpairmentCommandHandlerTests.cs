// <copyright file="AddGoodwillImpairmentCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AddGoodwillImpairmentCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsTheImpairmentAndReturnsTheAcquisitionWithAllOfThem()
    {
        var acquisition = _harness.AddAcquisition(_harness.AddGroup(), _harness.Parent);
        _ = _harness.AddImpairment(acquisition, 2025);

        var dto = await Handler().Handle(new AddGoodwillImpairmentCommand(acquisition.Id) { FiscalYear = 2026, Amount = 12.5m }, CancellationToken.None);

        var stored = Assert.Single(_harness.Impairments.Added);
        Assert.Equal((2026, 12.5m), (stored.FiscalYear, stored.Amount));
        Assert.Equal(acquisition.Id, dto.Id);
        Assert.Equal([2025, 2026], dto.Impairments.Select(i => i.FiscalYear));
        Assert.Equal("12.5000", dto.Impairments[1].Amount);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnUnknownAcquisitionIsNotFound()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new AddGoodwillImpairmentCommand(Guid.NewGuid()) { FiscalYear = 2026, Amount = 1m }, CancellationToken.None));

        Assert.Empty(_harness.Impairments.Added);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private AddGoodwillImpairmentCommandHandler Handler() => new(_harness.AcquisitionStore, _harness.Impairments, _harness.UnitOfWork.Object);
}
