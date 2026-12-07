// <copyright file="Us1099YearsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class Us1099YearsTests
{
    [Fact]
    public void Bounds_GivesTheFirstAndTheLastDay()
    {
        var (first, last) = Us1099Years.Bounds(2026);

        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)), (first, last));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData(2000, true)]
    [InlineData(2026, true)]
    [InlineData(2100, true)]
    [InlineData(1999, false)]
    [InlineData(2101, false)]
    public void InYearRange_AcceptsAMissingYearOrOneBetween2000And2100(int? year, bool valid)
    {
        var result = new YearValidator().Validate(new YearHolder(year));

        Assert.Equal(valid, result.IsValid);
    }

    [Fact]
    public void InYearRange_RejectsAMissingRule() =>
        Assert.Throws<ArgumentNullException>(() => Us1099Years.InYearRange<YearHolder>(null!));

    private sealed record YearHolder(int? Year);

    private sealed class YearValidator : AbstractValidator<YearHolder>
    {
        public YearValidator()
        {
            _ = RuleFor(h => h.Year).InYearRange();
        }
    }
}
