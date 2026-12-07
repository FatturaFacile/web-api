// <copyright file="EnasarcoContributionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class EnasarcoContributionTests
{
    [Fact]
    public void Calculate_TaxesTheCommissionsUnderTheCeiling()
    {
        var result = EnasarcoContribution.Calculate(500m, 0m, Parameter(10m, 50m, 1000m));

        Assert.Equal((500m, 25m, 25m, 50m), (result.SubjectBase, result.AgentWithheld, result.PrincipalAmount, result.TotalDue));
    }

    [Fact]
    public void Calculate_StopsAtTheCeilingLeftAfterTheEarlierQuarters()
    {
        var result = EnasarcoContribution.Calculate(500m, 800m, Parameter(10m, 50m, 1000m));

        Assert.Equal((200m, 10m, 10m, 20m), (result.SubjectBase, result.AgentWithheld, result.PrincipalAmount, result.TotalDue));
    }

    [Fact]
    public void Calculate_ACeilingThatIsUsedUpLeavesNothing()
    {
        var result = EnasarcoContribution.Calculate(500m, 1500m, Parameter(10m, 50m, 1000m));

        Assert.Equal((0m, 0m, 0m, 0m), (result.SubjectBase, result.AgentWithheld, result.PrincipalAmount, result.TotalDue));
    }

    [Fact]
    public void Calculate_NegativeCommissionsAreClampedToZero()
    {
        var result = EnasarcoContribution.Calculate(-50m, 0m, Parameter(10m, 50m, 1000m));

        Assert.Equal(0m, result.TotalDue);
    }

    [Fact]
    public void Calculate_RoundsEachStepToCents()
    {
        var result = EnasarcoContribution.Calculate(100.01m, 0m, Parameter(10.5m, 33.33m, 1000m));

        Assert.Equal((100.01m, 3.5m, 7m, 10.5m), (result.SubjectBase, result.AgentWithheld, result.PrincipalAmount, result.TotalDue));
    }

    [Theory]
    [InlineData(0, 0, 100)]
    [InlineData(100, 100, 0)]
    public void Calculate_SplitsTheContributionByTheAgentShare(int share, int expectedAgent, int expectedPrincipal)
    {
        var result = EnasarcoContribution.Calculate(1000m, 0m, Parameter(10m, share, 1000m));

        Assert.Equal((expectedAgent, expectedPrincipal, 100m), (result.AgentWithheld, result.PrincipalAmount, result.TotalDue));
    }

    [Fact]
    public void Calculate_RejectsMissingParameters() =>
        Assert.Throws<ArgumentNullException>(() => EnasarcoContribution.Calculate(1m, 0m, null!));

    private static EnasarcoParameter Parameter(decimal rate, decimal share, decimal ceiling)
    {
        var parameter = new EnasarcoParameter(2026, "single_mandate");
        parameter.Apply(rate, share, ceiling, 0m, "Test");
        return parameter;
    }
}
