// <copyright file="SwissVatQuadraturaValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.Enums;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat;

public sealed class SwissVatQuadraturaValidatorTests
{
    [Fact]
    public void Validate_NullResult_Throws() => Assert.Throws<ArgumentNullException>(() => SwissVatQuadraturaValidator.Validate(null!, null));

    [Theory]
    [InlineData(SwissVatMethod.Effective)]
    [InlineData(SwissVatMethod.Saldosteuersatz)]
    public void AConsistentCalculation_PassesAllNineChecks(SwissVatMethod method)
    {
        var report = SwissVatQuadraturaValidator.Validate(Calculate(method), SwissVatHarness.ValidUid);

        Assert.True(report.Passed);
        Assert.Equal(9, report.Checks.Count);
        Assert.All(report.Checks, c => Assert.True(c.Passed, c.Code));
        Assert.Equal((0, 0), (report.BlockersCount, report.WarningsCount));
        Assert.Empty(report.Blockers);
        Assert.Empty(report.Warnings);
        Assert.Equal("swiss_vat.quadratura.q1_turnover_balance", report.Checks[0].MessageKey);
    }

    [Fact]
    public void MissingUidAndPendingEntries_OnlyWarn()
    {
        var report = SwissVatQuadraturaValidator.Validate(Calculate(SwissVatMethod.Effective), null, 2);

        Assert.True(report.Passed);
        Assert.Equal(["Q8_UID_MWST_PRESENT", "Q9_UNCONFIRMED_BEZUGSTEUER"], report.Warnings.Select(c => c.Code));
        Assert.Equal(2, report.WarningsCount);
        Assert.Equal(2, report.Checks[8].Params["count"]);
        Assert.Equal("2", report.Checks[8].Actual);
    }

    [Fact]
    public void ABrokenBalance_Blocks()
    {
        var broken = Calculate(SwissVatMethod.Effective) with { Box299TaxableTurnover = 1m, Box399TotalOutputTax = 1m, Box479TotalInputTax = 5m, BezugsteuerTax = 9m };

        var report = SwissVatQuadraturaValidator.Validate(broken, SwissVatHarness.ValidUid);

        Assert.False(report.Passed);
        Assert.Equal(report.BlockersCount, report.Blockers.Count);
        Assert.Equal(
            ["Q1_TURNOVER_BALANCE", "Q3_TAXABLE_BASE_MATCH", "Q4_OUTPUT_TAX_SUM", "Q5_INPUT_TAX_BALANCE", "Q6_NET_SETTLEMENT_BALANCE", "Q7_BEZUGSTEUER_CONSISTENCY"],
            report.Blockers.Select(c => c.Code));
    }

    [Fact]
    public void AResultWithoutBoxes_CountsThemAsZero()
    {
        var empty = Calculate(SwissVatMethod.Effective) with { Boxes = [] };

        var report = SwissVatQuadraturaValidator.Validate(empty, SwissVatHarness.ValidUid);

        Assert.Contains(report.Blockers, c => string.Equals(c.Code, "Q3_TAXABLE_BASE_MATCH", StringComparison.Ordinal) && string.Equals(c.Actual, "0.00", StringComparison.Ordinal));
    }

    private static SwissVatCalculationResult Calculate(SwissVatMethod method) => SwissVatCalculator.Calculate(new SwissVatCalculationInput(
        new DateOnly(2026, 1, 1),
        new DateOnly(2026, 3, 31),
        method,
        SwissVatConsiderationBasis.Agreed,
        [new(1000m, 8.1m), new(50m, 0m)],
        [new(100m, 8.1m)],
        []));
}
