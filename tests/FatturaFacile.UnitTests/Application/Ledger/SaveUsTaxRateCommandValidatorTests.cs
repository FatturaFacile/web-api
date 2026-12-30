// <copyright file="SaveUsTaxRateCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveUsTaxRateCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await Validator().ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsTheBoundaryRates()
    {
        var zero = await Validator().ValidateAsync(Valid() with { RatePercent = Some<decimal?>(0m) });
        var top = await Validator().ValidateAsync(Valid() with { RatePercent = Some<decimal?>(25m) });

        Assert.True(zero.IsValid);
        Assert.True(top.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheRateAndTheFirstDayOnCreation()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxRateCommand());

        Assert.Equal(["effective_from", "rate_percent"], Names(result));
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(25.1)]
    public async Task Validate_RejectsARateOutOfRange(double rate)
    {
        var result = await Validator().ValidateAsync(Valid() with { RatePercent = Some<decimal?>(Math.Round((decimal)rate, 8, MidpointRounding.ToEven)) });

        Assert.Equal(["rate_percent"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsALastDayBeforeTheFirstOnCreation()
    {
        var before = await Validator().ValidateAsync(Valid() with { EffectiveTo = Some<DateOnly?>(new DateOnly(2025, 12, 31)) });
        var same = await Validator().ValidateAsync(Valid() with { EffectiveTo = Some<DateOnly?>(new DateOnly(2026, 1, 1)) });

        Assert.Equal(["effective_to"], Names(before));
        Assert.True(same.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFieldsAndDoesNotCompareThePeriods()
    {
        var empty = await Validator().ValidateAsync(new SaveUsTaxRateCommand(RateId: Guid.NewGuid()));
        var periods = await Validator().ValidateAsync(new SaveUsTaxRateCommand(RateId: Guid.NewGuid()) { EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)), EffectiveTo = Some<DateOnly?>(new DateOnly(2025, 1, 1)) });

        Assert.True(empty.IsValid);
        Assert.True(periods.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullFields()
    {
        var result = await Validator().ValidateAsync(new SaveUsTaxRateCommand(RateId: Guid.NewGuid()) { RatePercent = Some<decimal?>(null), EffectiveFrom = Some<DateOnly?>(null), AppliesToShipping = Some<bool?>(null) });

        Assert.Equal(["applies_to_shipping", "effective_from", "rate_percent"], Names(result));
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveUsTaxRateCommand Valid() => new(JurisdictionId: Guid.NewGuid())
    {
        RatePercent = Some<decimal?>(7.25m),
        EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)),
    };

    private static IEnumerable<string> Names(FluentValidation.Results.ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    private static SaveUsTaxRateCommandValidator Validator() => new();
}
