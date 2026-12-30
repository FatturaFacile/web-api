// <copyright file="BusinessIntelligenceMappingProfileTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BusinessIntelligence;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.BusinessIntelligence;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.BusinessIntelligence;

/// <summary>The business intelligence maps.</summary>
public sealed class BusinessIntelligenceMappingProfileTests
{
    /// <summary>Missing JSON columns map to empty documents and the rectangle is grouped.</summary>
    [Fact]
    public void Map_BuildsTheDtos()
    {
        var configuration = new MapperConfiguration(c => c.AddProfile<BusinessIntelligenceMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();

        var widget = mapper.Map<WidgetDto>(new BiDashboardWidget { Title = "Sales", LayoutX = 1, LayoutY = 2, LayoutW = 3, LayoutH = 4 });
        var dashboard = mapper.Map<DashboardDto>(new BiDashboard { Name = "Board" });

        Assert.Equal(new WidgetLayoutDto(1, 2, 3, 4), widget.Layout);
        Assert.Equal("[]", widget.CalculatedMeasures);
        Assert.Equal("{}", widget.Config);
        Assert.Null(widget.Spec);
        Assert.Equal("{}", dashboard.Filters);
    }
}
