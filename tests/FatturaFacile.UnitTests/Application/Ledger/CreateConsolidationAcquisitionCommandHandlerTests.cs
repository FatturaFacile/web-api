// <copyright file="CreateConsolidationAcquisitionCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateConsolidationAcquisitionCommandHandlerTests
{
    private readonly ConsolidationHarness _harness = new();

    [Fact]
    public async Task Handle_AddsTheAcquisitionWithItsAdjustmentsAndSavesBeforeReadingThemBack()
    {
        var group = _harness.AddGroup();
        var command = new CreateConsolidationAcquisitionCommand(group.Id)
        {
            MemberTenantId = _harness.Subsidiary.Id,
            AcquisitionDate = new DateOnly(2026, 3, 31),
            Cost = 900m,
            NetAssetsAtAcquisition = 1000m,
            AcquiredPercentage = 80m,
            ExpectedFutureCharges = 40m,
            ProvisionReleaseYears = 4,
            InputCurrency = "chf",
            RecogniseDeferredTax = true,
            DeferredTaxRate = 24m,
            FairValueAdjustments =
            [
                new ConsolidationFairValueInput("2000", "Land", "asset", 120.5m, 10),
                new ConsolidationFairValueInput("3000", null, "liability", -20m, null),
            ],
        };

        var dto = await Handler().Handle(command, CancellationToken.None);

        var stored = Assert.Single(_harness.Acquisitions.Added);
        Assert.Equal((stored.Id, group.Id, _harness.Subsidiary.Id, "2026-03-31"), (dto.Id, dto.GroupId, dto.MemberTenantId, dto.AcquisitionDate));
        Assert.Equal(("900.0000", "1000.0000", "80.0000", "40.0000", 4, "CHF", true, "24.0000"), (dto.Cost, dto.NetAssetsAtAcquisition, dto.AcquiredPercentage, dto.ExpectedFutureCharges, dto.ProvisionReleaseYears, dto.InputCurrency, dto.RecogniseDeferredTax, dto.DeferredTaxRate));
        Assert.Equal(2, _harness.Adjustments.Added.Count);
        Assert.Equal(["2000", "3000"], dto.FairValueAdjustments.Select(a => a.AccountCode));
        Assert.Equal(("Land", "asset", "120.5000", 10), (dto.FairValueAdjustments[0].AccountName, dto.FairValueAdjustments[0].AccountType, dto.FairValueAdjustments[0].Amount, dto.FairValueAdjustments[0].UsefulLifeYears));
        Assert.Empty(dto.Impairments);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TheOptionalTermsDefault()
    {
        var group = _harness.AddGroup();

        var dto = await Handler().Handle(
            new CreateConsolidationAcquisitionCommand(group.Id) { MemberTenantId = _harness.Parent.Id, AcquisitionDate = new DateOnly(2026, 1, 1), NetAssetsAtAcquisition = 5m },
            CancellationToken.None);

        Assert.Equal((null, null, null, null, null, false, null), (dto.Cost, dto.AcquiredPercentage, dto.ExpectedFutureCharges, dto.ProvisionReleaseYears, dto.InputCurrency, dto.RecogniseDeferredTax, dto.DeferredTaxRate));
        Assert.Empty(dto.FairValueAdjustments);
        Assert.Empty(_harness.Adjustments.Added);
    }

    [Fact]
    public async Task Handle_AnUnknownGroupIsNotFound()
    {
        var command = new CreateConsolidationAcquisitionCommand(Guid.NewGuid()) { MemberTenantId = _harness.Parent.Id, AcquisitionDate = new DateOnly(2026, 1, 1), NetAssetsAtAcquisition = 5m };

        await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(command, CancellationToken.None));

        Assert.Empty(_harness.Acquisitions.Added);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private CreateConsolidationAcquisitionCommandHandler Handler() =>
        new(_harness.Store, _harness.Acquisitions, _harness.Adjustments, _harness.AcquisitionStore, _harness.UnitOfWork.Object);
}
