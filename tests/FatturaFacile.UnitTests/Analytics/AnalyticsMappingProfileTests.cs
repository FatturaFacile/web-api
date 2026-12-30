// <copyright file="AnalyticsMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Analytics;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class AnalyticsMappingProfileTests
{
    [Fact]
    public void SavedReport_MapsItsIndicators()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<AnalyticsMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();

        var dto = configuration.CreateMapper().Map<ReportDefinitionDto>(new ReportDefinition { Name = "A", KpisJson = ReportKpis.Write(["sales"]) });

        Assert.Equal(["sales"], dto.Kpis);
    }
}
