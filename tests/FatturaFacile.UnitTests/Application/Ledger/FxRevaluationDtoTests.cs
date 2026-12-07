// <copyright file="FxRevaluationDtoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FxRevaluations;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FxRevaluationDtoTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    [Fact]
    public void From_WritesTheRateWithEightDecimalsAndTheAmountsWithFour()
    {
        var revaluation = new FxRevaluation(YearEnd, FxRevaluationSides.Payable, "USD", Guid.NewGuid(), 1.1m, 1000m, 900m, 909.09m, 9.09m, 3);

        var dto = FxRevaluationDto.From(revaluation);

        Assert.Equal((revaluation.Id, "2026-12-31", "payable", "USD", revaluation.AccountId), (dto.Id, dto.RevaluationDate, dto.Side, dto.Currency, dto.AccountId));
        Assert.Equal(("1.10000000", "1000.0000", "900.0000", "909.0900", "9.0900", 3), (dto.ClosingRate, dto.OpenAmount, dto.BookValue, dto.RevaluedValue, dto.Difference, dto.OpenItems));
        Assert.Null(dto.JournalEntryId);
        Assert.Null(dto.ReversalDate);
        Assert.False(dto.ImparityDeferred);
        Assert.Null(dto.TreatmentApplied);
    }

    [Fact]
    public void From_ShowsThePostedEntryAndItsReversalDate()
    {
        var revaluation = new FxRevaluation(YearEnd, FxRevaluationSides.Receivable, "GBP", Guid.NewGuid(), 0.85m, 100m, 120m, 117.65m, -2.35m, 1);
        var entry = Guid.NewGuid();
        revaluation.Post(entry, YearEnd.AddDays(1), imparityDeferred: true, UnrealisedGainTreatments.Provision);

        var dto = FxRevaluationDto.From(revaluation);

        Assert.Equal((entry, "2027-01-01", true, UnrealisedGainTreatments.Provision, "-2.3500"), (dto.JournalEntryId, dto.ReversalDate, dto.ImparityDeferred, dto.TreatmentApplied, dto.Difference));
    }

    [Fact]
    public void From_RejectsANullRevaluation() =>
        Assert.Throws<ArgumentNullException>(() => FxRevaluationDto.From(null!));
}
