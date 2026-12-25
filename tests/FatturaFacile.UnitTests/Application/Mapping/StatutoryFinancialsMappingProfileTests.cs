// <copyright file="StatutoryFinancialsMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.StatutoryFinancials;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class StatutoryFinancialsMappingProfileTests
{
    [Fact]
    public void Configuration_IsValid() => Configuration().AssertConfigurationIsValid();

    [Fact]
    public void Map_Dossier_WritesTheNetResult()
    {
        var dossier = new StatutoryDossier { NetResult = 10m, BalanceSheetJson = "{}" };

        var dto = Configuration().CreateMapper().Map<DossierSummaryDto>(dossier);

        Assert.Equal("10.0000", dto.NetResult);
        Assert.True(dto.HasStatements);
    }

    private static MapperConfiguration Configuration() =>
        new(cfg => cfg.AddProfile<StatutoryFinancialsMappingProfile>(), NullLoggerFactory.Instance);
}
