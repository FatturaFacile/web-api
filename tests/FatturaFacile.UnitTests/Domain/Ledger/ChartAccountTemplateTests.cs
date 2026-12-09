// <copyright file="ChartAccountTemplateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class ChartAccountTemplateTests
{
    [Fact]
    public void Constructor_KeepsTheKeyAndTheDefaults()
    {
        var template = new ChartAccountTemplate("ch_kmu_pme");

        Assert.Equal("ch_kmu_pme", template.Key);
        Assert.Equal("{}", template.TextsJson);
        Assert.Equal("[]", template.NodesJson);
        Assert.Null(template.DefaultMappingsJson);
        Assert.True(template.IsActive);
    }

    [Fact]
    public void Refresh_ReplacesTheDefinition()
    {
        var template = new ChartAccountTemplate("fr_pcg");

        template.Refresh("pcg", "FR", "EUR", /*lang=json,strict*/ "{\"a\":1}", "[1]", "[2]", isActive: false);

        Assert.Equal("pcg", template.Standard);
        Assert.Equal("FR", template.Country);
        Assert.Equal("EUR", template.Currency);
        Assert.Equal(/*lang=json,strict*/ "{\"a\":1}", template.TextsJson);
        Assert.Equal("[1]", template.NodesJson);
        Assert.Equal("[2]", template.DefaultMappingsJson);
        Assert.False(template.IsActive);
    }

    [Fact]
    public void AssignTenant_StampsTheTenant()
    {
        var template = new ChartAccountTemplate("fr_pcg");
        var tenant = Guid.NewGuid();

        template.AssignTenant(tenant);

        Assert.Equal(tenant, template.TenantId);
    }
}
