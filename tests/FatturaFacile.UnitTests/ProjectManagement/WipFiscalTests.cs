// <copyright file="WipFiscalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Wip;

namespace FatturaFacile.UnitTests.ProjectManagement;

/// <summary>The fiscal strategy of the work in progress valuation.</summary>
public sealed class WipFiscalTests
{
    /// <summary>Switzerland is valued under Swiss GAAP FER 22, everything else under OIC 23.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="expected">The expected.</param>
    [Theory]
    [InlineData("CH", "Swiss GAAP FER 22")]
    [InlineData("ch", "Swiss GAAP FER 22")]
    [InlineData("IT", "OIC 23")]
    [InlineData("", "OIC 23")]
    public void Standard_FollowsTheJurisdiction(string jurisdiction, string expected) =>
        Assert.Equal(expected, WipFiscal.Standard(jurisdiction));

    /// <summary>The provision is the loss of the estimate over the part of the work still to do.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="estimated">The estimated.</param>
    /// <param name="ratio">The ratio.</param>
    /// <param name="expected">The expected.</param>
    [Theory]
    [InlineData(1000, 1500, 0.4, 300)]
    [InlineData(1000, 900, 0.4, 0)]
    [InlineData(1000, 1500, 1.2, 0)]
    [InlineData(1000, 1500, 1, 0)]
    public void ExpectedLossProvision_IsTheLossOverTheRemainingWork(int contract, int estimated, double ratio, int expected) =>
        Assert.Equal(expected, WipFiscal.ExpectedLossProvision(contract, estimated, Math.Round((decimal)ratio, 8, MidpointRounding.ToEven)));
}
