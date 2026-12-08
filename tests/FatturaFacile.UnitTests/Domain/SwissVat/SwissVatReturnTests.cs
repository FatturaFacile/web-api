// <copyright file="SwissVatReturnTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.UnitTests.Domain.SwissVat;

public sealed class SwissVatReturnTests
{
    [Fact]
    public void ApplyCalculation_SetsTheStatusFromTheQuadratura()
    {
        var swissReturn = Create();

        swissReturn.ApplyCalculation(Figures(passed: false));
        var failed = swissReturn.Status;
        swissReturn.ApplyCalculation(Figures(passed: true) with { Currency = "EUR" });

        Assert.Equal(("calculated", "validated", "EUR"), (failed, swissReturn.Status, swissReturn.Currency));
    }

    [Fact]
    public void AFinalizedReturn_CannotBeCalculatedOrFinalizedAgain()
    {
        var swissReturn = Create();
        swissReturn.ApplyCalculation(Figures(passed: true));
        swissReturn.Finalize(Guid.NewGuid(), DateTime.UtcNow);

        Assert.True(swissReturn.IsLocked);
        Assert.Throws<InvalidOperationException>(() => swissReturn.ApplyCalculation(Figures(passed: true)));
        Assert.Throws<InvalidOperationException>(() => swissReturn.Finalize(null, DateTime.UtcNow));
    }

    [Fact]
    public void Finalize_NeedsAPassedCalculation()
    {
        var draft = Create();
        var failed = Create();
        failed.ApplyCalculation(Figures(passed: false));

        Assert.Throws<InvalidOperationException>(() => draft.Finalize(null, DateTime.UtcNow));
        Assert.Throws<InvalidOperationException>(() => failed.Finalize(null, DateTime.UtcNow));
    }

    [Fact]
    public void MarkApplied_OnlyMovesAnApprovedAdjustment()
    {
        var adjustment = new SwissVatInputTaxAdjustment(new InputTaxAdjustmentValues("autoconsumo", new DateOnly(2026, 3, 1), null, "Laptop", null, null, null, null, null, 10m, null));

        Assert.Throws<InvalidOperationException>(adjustment.MarkApplied);
        adjustment.Approve(null);
        adjustment.MarkApplied();

        Assert.Equal(SwissVatVocabulary.StatusApplied, adjustment.Status);
        Assert.False(adjustment.IsDraft);
    }

    private static SwissVatReturn Create() => new(2026, "quarterly", 1, "2026-Q1", new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 31));

    private static SwissVatReturnFigures Figures(bool passed) =>
        new("effective", "agreed", 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, "{}", passed, "{}", "[]");
}
