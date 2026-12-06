// <copyright file="SaveDimensionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Dimensions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveDimensionCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesAnActiveCostCenter()
    {
        var command = new SaveDimensionCommand(DimensionKind.CostCenter) { Code = new Optional<string?>("CC-1"), Name = new Optional<string?>("Marketing") };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal(("CC-1", "Marketing", true), (dto.Code, dto.Name, dto.IsActive));
        var stored = Assert.Single(_harness.CostCenters.Items);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Empty(_harness.ProfitCenters.Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_CreatesAnInactiveProfitCenterWhenAsked()
    {
        var command = new SaveDimensionCommand(DimensionKind.ProfitCenter)
        {
            Code = new Optional<string?>("PC-1"),
            Name = new Optional<string?>("Retail"),
            IsActive = new Optional<bool?>(false),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.False(dto.IsActive);
        Assert.Equal("PC-1", Assert.Single(_harness.ProfitCenters.Items).Code);
        Assert.Empty(_harness.CostCenters.Items);
    }

    [Fact]
    public async Task Handle_ChangesOnlyTheFieldsThatWereSent()
    {
        var center = new CostCenter("CC-1", "Marketing");
        _harness.CostCenters.Items.Add(center);

        var dto = await CreateHandler().Handle(new SaveDimensionCommand(DimensionKind.CostCenter, center.Id) { Name = new Optional<string?>("Sales") }, CancellationToken.None);
        var deactivated = await CreateHandler().Handle(new SaveDimensionCommand(DimensionKind.CostCenter, center.Id) { IsActive = new Optional<bool?>(false) }, CancellationToken.None);

        Assert.Equal(("CC-1", "Sales", true), (dto.Code, dto.Name, dto.IsActive));
        Assert.Equal(("CC-1", "Sales", false), (deactivated.Code, deactivated.Name, deactivated.IsActive));
    }

    [Fact]
    public async Task Handle_ChangesAProfitCenter()
    {
        var center = new ProfitCenter("PC-1", "Retail");
        _harness.ProfitCenters.Items.Add(center);

        var dto = await CreateHandler().Handle(new SaveDimensionCommand(DimensionKind.ProfitCenter, center.Id) { Code = new Optional<string?>("PC-2") }, CancellationToken.None);

        Assert.Equal("PC-2", dto.Code);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownCostCenter()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new SaveDimensionCommand(DimensionKind.CostCenter, Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(LedgerErrors.CostCenterNotFound, error.Code);
    }

    [Fact]
    public async Task Handle_RejectsAnUnknownProfitCenterAndNeverTouchesTheCostCenters()
    {
        _harness.CostCenters.Items.Add(new CostCenter("CC-1", "Marketing"));

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new SaveDimensionCommand(DimensionKind.ProfitCenter, _harness.CostCenters.Items[0].Id), CancellationToken.None));

        Assert.Equal(LedgerErrors.ProfitCenterNotFound, error.Code);
    }

    private SaveDimensionCommandHandler CreateHandler() => new(_harness.CostCenters, _harness.ProfitCenters, _harness.UnitOfWork.Object);
}
