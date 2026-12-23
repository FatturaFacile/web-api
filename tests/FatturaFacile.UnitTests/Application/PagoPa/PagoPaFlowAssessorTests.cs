// <copyright file="PagoPaFlowAssessorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PagoPa;
using FatturaFacile.Domain.PagoPaEbillHub;

namespace FatturaFacile.UnitTests.Application.PagoPa;

/// <summary>Checking a flow of the settlement against its lines and against the bank credit.</summary>
public sealed class PagoPaFlowAssessorTests
{
    /// <summary>Without a bank credit the flow stays imported, whatever its figures say.</summary>
    [Fact]
    public void Assess_WithoutACredit_LeavesTheFlowImported()
    {
        var assessment = PagoPaFlowAssessor.Assess(Flow(300, 2), [Line("I1", 100), Line("I2", 200)], bankCents: null);

        Assert.Equal(FdrStatuses.Imported, assessment.Status);
        Assert.Equal(0, assessment.DiscrepancyCents);
        Assert.Empty(assessment.Notes);
    }

    /// <summary>A credit that agrees with a flow whose lines are all known closes it.</summary>
    [Fact]
    public void Assess_ACreditThatAgrees_ReconcilesTheFlow()
    {
        var assessment = PagoPaFlowAssessor.Assess(Flow(300, 2), [Line("I1", 100), Line("I2", 200)], 300);

        Assert.Equal(FdrStatuses.Reconciled, assessment.Status);
        Assert.Equal(0, assessment.DiscrepancyCents);
        Assert.Empty(assessment.Notes);
    }

    /// <summary>A credit that differs from the flow is a discrepancy, with its size.</summary>
    [Fact]
    public void Assess_ACreditThatDiffers_IsADiscrepancy()
    {
        var assessment = PagoPaFlowAssessor.Assess(Flow(300, 2), [Line("I1", 100), Line("I2", 200)], 250);

        Assert.Equal(FdrStatuses.Discrepancy, assessment.Status);
        Assert.Equal(-50, assessment.DiscrepancyCents);
        Assert.Equal(["The bank credit differs from the flow by -50 cents."], assessment.Notes);
    }

    /// <summary>Lines that match nothing, or are not the amount owed, keep the flow from closing; a revoked line is not counted as paid.</summary>
    [Fact]
    public void Assess_LinesThatAreNotClean_KeepTheFlowOpen()
    {
        var assessment = PagoPaFlowAssessor.Assess(
            Flow(300, 3),
            [Line("I1", 100), Line("I2", 200, FdrItemMatchStatuses.Mismatch), Line("I3", 50, FdrItemMatchStatuses.Unmatched, "9")],
            300);

        Assert.Equal(FdrStatuses.Matched, assessment.Status);
        Assert.Equal(0, assessment.DiscrepancyCents);
        Assert.Equal(["The payment I2 is not the amount owed.", "The payment I3 matches no debt position."], assessment.Notes);
    }

    /// <summary>The figures a flow states are checked against its lines, with and without a credit.</summary>
    [Fact]
    public void Assess_TheFiguresOfTheFlow_AreCheckedAgainstItsLines()
    {
        var without = PagoPaFlowAssessor.Assess(Flow(500, 3), [Line("I1", 100)], bankCents: null);
        var with = PagoPaFlowAssessor.Assess(Flow(500, 1), [Line("I1", 100)], 100);

        Assert.Equal(FdrStatuses.Discrepancy, without.Status);
        Assert.Equal(400, without.DiscrepancyCents);
        Assert.Equal(
            ["The flow states a total of 500 cents, its payments add up to 100 cents.", "The flow states 3 payments and carries 1."],
            without.Notes);
        Assert.Equal(FdrStatuses.Matched, with.Status);
        Assert.Equal(400, with.DiscrepancyCents);
        Assert.Single(with.Notes);
    }

    /// <summary>The arguments are checked.</summary>
    [Fact]
    public void Assess_ChecksItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => PagoPaFlowAssessor.Assess(null!, [], bankCents: null));
        Assert.Throws<ArgumentNullException>(() => PagoPaFlowAssessor.Assess(Flow(0, 0), null!, bankCents: null));
    }

    private static PagoPaFdrFlow Flow(long total, int count) => new() { TotalAmountCents = total, TotalPaymentsCount = count };

    private static PagoPaFdrFlowItem Line(string iuv, long cents, string match = FdrItemMatchStatuses.Matched, string outcome = "0") =>
        new() { Iuv = iuv, PaidAmountCents = cents, MatchStatus = match, OutcomeCode = outcome };
}
