// <copyright file="TransferPricingMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class TransferPricingMappingProfileTests
{
    [Fact]
    public void Configuration_IsValid() => Configuration().AssertConfigurationIsValid();

    [Fact]
    public void Map_Agreement_WritesPercentagesAsDecimalStrings()
    {
        var agreement = new TransferPricingAgreement { MarkupPercentage = 7.5m, VatRate = 8.1m };

        var dto = Configuration().CreateMapper().Map<AgreementDto>(agreement);

        Assert.Equal("7.5000", dto.MarkupPercentage);
        Assert.Equal("8.10", dto.VatRate);
        Assert.Empty(dto.SharedCostCenterIds);
    }

    [Fact]
    public void Map_Benchmark_WithoutTenant_IsGlobal() =>
        Assert.True(Configuration().CreateMapper().Map<BenchmarkDto>(new BenchmarkCorridor()).IsGlobal);

    private static MapperConfiguration Configuration() =>
        new(cfg => cfg.AddProfile<TransferPricingMappingProfile>(), NullLoggerFactory.Instance);
}
