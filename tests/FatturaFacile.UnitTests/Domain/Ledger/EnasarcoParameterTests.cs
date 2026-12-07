// <copyright file="EnasarcoParameterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class EnasarcoParameterTests
{
    [Fact]
    public void Constructor_KeepsTheYearAndTheAgentType()
    {
        var parameter = new EnasarcoParameter(2026, "multi_mandate");

        Assert.Equal((2026, "multi_mandate", string.Empty, 0m), (parameter.Year, parameter.AgentType, parameter.Source, parameter.RatePercent));
    }

    [Fact]
    public void Constructor_RejectsAnUnknownAgentType() =>
        Assert.Throws<ArgumentException>(() => new EnasarcoParameter(2026, "other"));

    [Fact]
    public void Apply_ReplacesTheFigures()
    {
        var parameter = new EnasarcoParameter(2026, "single_mandate");

        parameter.Apply(17.5m, 50m, 40000m, 400m, " Circular 1 ");

        Assert.Equal((17.5m, 50m, 40000m, 400m, "Circular 1"), (parameter.RatePercent, parameter.AgentSharePercent, parameter.AnnualCeiling, parameter.MinimumContribution, parameter.Source));
    }

    [Fact]
    public void Apply_RequiresASource()
    {
        var parameter = new EnasarcoParameter(2026, "single_mandate");

        _ = Assert.ThrowsAny<ArgumentException>(() => parameter.Apply(1m, 1m, 1m, 0m, " "));
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var parameter = new EnasarcoParameter(2026, "single_mandate");
        var tenant = Guid.NewGuid();

        parameter.AssignTenant(tenant);

        Assert.Equal(tenant, parameter.TenantId);
    }
}
