// <copyright file="ResponsibilityCentersMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Application.ResponsibilityCenters;
using FatturaFacile.Domain.ResponsibilityCenters;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.Mapping;

public sealed class ResponsibilityCentersMappingProfileTests
{
    [Fact]
    public void Configuration_IsValid() => Configuration().AssertConfigurationIsValid();

    [Fact]
    public void Map_Center_WritesAmountsAsDecimalStrings()
    {
        var center = new ResponsibilityCenter { InvestedCapital = 1000m, InternalMarkupPct = 5m };

        var dto = Configuration().CreateMapper().Map<ResponsibilityCenterNodeDto>(center);

        Assert.Equal("1000.00", dto.InvestedCapital);
        Assert.Equal("5.0000", dto.InternalMarkupPct);
        Assert.Empty(dto.Children);
    }

    private static MapperConfiguration Configuration() =>
        new(cfg => cfg.AddProfile<ResponsibilityCentersMappingProfile>(), NullLoggerFactory.Instance);
}
