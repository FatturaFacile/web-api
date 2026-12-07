// <copyright file="ConsolidationAcquisitionDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ConsolidationAcquisitionDtoTests
{
    [Fact]
    public void From_FormatsTheAmountsAndKeepsTheChildren()
    {
        var acquisition = new ConsolidationAcquisition(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 3, 1), 500m);
        acquisition.Describe(900m, 80m, "usd", 20m, 5);
        acquisition.SetDeferredTax(recognise: true, 24m);
        var adjustment = new ConsolidationFairValueAdjustment(acquisition.Id, "2000", null, "asset", 5m, null);
        var impairment = new ConsolidationGoodwillImpairment(acquisition.Id, 2026, 2m);

        var dto = ConsolidationAcquisitionDto.From(acquisition, [adjustment], [impairment]);

        Assert.Equal((acquisition.Id, acquisition.GroupId, acquisition.MemberTenantId, "2026-03-01"), (dto.Id, dto.GroupId, dto.MemberTenantId, dto.AcquisitionDate));
        Assert.Equal(("900.0000", "500.0000", "80.0000", true, "24.0000"), (dto.Cost, dto.NetAssetsAtAcquisition, dto.AcquiredPercentage, dto.RecogniseDeferredTax, dto.DeferredTaxRate));
        Assert.Equal(("USD", "20.0000", 5), (dto.InputCurrency, dto.ExpectedFutureCharges, dto.ProvisionReleaseYears));
        Assert.Equal("5.0000", Assert.Single(dto.FairValueAdjustments).Amount);
        Assert.Equal("2.0000", Assert.Single(dto.Impairments).Amount);
    }

    [Fact]
    public void From_LeavesTheOptionalAmountsEmpty()
    {
        var acquisition = new ConsolidationAcquisition(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 3, 1), 500m);

        var dto = ConsolidationAcquisitionDto.From(acquisition, [], []);

        Assert.Null(dto.Cost);
        Assert.Null(dto.AcquiredPercentage);
        Assert.Null(dto.DeferredTaxRate);
        Assert.Null(dto.ExpectedFutureCharges);
        Assert.Empty(dto.FairValueAdjustments);
        Assert.Empty(dto.Impairments);
    }

    [Fact]
    public void From_RejectsNullArguments()
    {
        var acquisition = new ConsolidationAcquisition(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 3, 1), 500m);

        Assert.Throws<ArgumentNullException>(() => ConsolidationAcquisitionDto.From(null!, [], []));
        Assert.Throws<ArgumentNullException>(() => ConsolidationAcquisitionDto.From(acquisition, null!, []));
        Assert.Throws<ArgumentNullException>(() => ConsolidationAcquisitionDto.From(acquisition, [], null!));
    }
}
