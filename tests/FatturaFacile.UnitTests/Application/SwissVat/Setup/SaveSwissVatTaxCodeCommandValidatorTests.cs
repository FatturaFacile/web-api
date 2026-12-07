// <copyright file="SaveSwissVatTaxCodeCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SaveSwissVatTaxCodeCommandValidatorTests
{
    private readonly SaveSwissVatTaxCodeCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsACompleteCreation()
    {
        var result = await _validator.ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheFieldsOfACreation()
    {
        var result = await _validator.ValidateAsync(new SaveSwissVatTaxCodeCommand());

        Assert.Equal(["afc_box", "code", "effective_from", "name", "rate_percent", "rate_type"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsBadValuesOnCreation()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            Code = Some<string?>(new string('c', 41)),
            Name = Some<string?>(new string('n', 161)),
            Description = Some<string?>(new string('d', 501)),
            RateType = Some<string?>("x"),
            ExemptionType = Some<string?>("x"),
            RatePercent = Some<decimal?>(100.5m),
            AfcBox = Some<string?>(new string('b', 11)),
            SssSectorCode = Some<string?>(new string('s', 31)),
        });

        Assert.Equal(["afc_box", "code", "description", "exemption_type", "name", "rate_percent", "rate_type", "sss_sector_code"], Names(result));
    }

    [Fact]
    public async Task Validate_RejectsANegativeRate()
    {
        var result = await _validator.ValidateAsync(Valid() with { RatePercent = Some<decimal?>(-1m) });

        Assert.Equal("The rate percent field must be at least 0.", Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_AcceptsTheBoundaryValuesAndANullExemptionType()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            Code = Some<string?>(new string('c', 40)),
            Name = Some<string?>(new string('n', 160)),
            RatePercent = Some<decimal?>(0m),
            ExemptionType = Some<string?>(null),
            AfcBox = Some<string?>(new string('b', 10)),
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_ComparesTheEndWithTheStartOnCreation()
    {
        var before = await _validator.ValidateAsync(Valid() with { EffectiveTo = Some<DateOnly?>(new DateOnly(2023, 12, 31)) });
        var same = await _validator.ValidateAsync(Valid() with { EffectiveTo = Some<DateOnly?>(new DateOnly(2024, 1, 1)) });
        var open = await _validator.ValidateAsync(Valid() with { EffectiveTo = Some<DateOnly?>(null) });

        Assert.Equal(["effective_to"], Names(before));
        Assert.True(same.IsValid);
        Assert.True(open.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsAnUpdateWithoutFieldsAndDoesNotCompareThePeriods()
    {
        var empty = await _validator.ValidateAsync(new SaveSwissVatTaxCodeCommand(Guid.NewGuid()));
        var periods = await _validator.ValidateAsync(new SaveSwissVatTaxCodeCommand(Guid.NewGuid()) { EffectiveFrom = Some<DateOnly?>(new DateOnly(2026, 1, 1)), EffectiveTo = Some<DateOnly?>(new DateOnly(2025, 1, 1)) });

        Assert.True(empty.IsValid);
        Assert.True(periods.IsValid);
    }

    [Fact]
    public async Task Validate_UpdateRejectsNullsOfTheRequiredFields()
    {
        var result = await _validator.ValidateAsync(new SaveSwissVatTaxCodeCommand(Guid.NewGuid())
        {
            Name = Some<string?>(null),
            AfcBox = Some<string?>(null),
            RateType = Some<string?>(null),
            ExemptionType = Some<string?>(null),
            RatePercent = Some<decimal?>(null),
            EffectiveFrom = Some<DateOnly?>(null),
            IsBezugsteuer = Some<bool?>(null),
            IsInputTaxDeductible = Some<bool?>(null),
            IsActive = Some<bool?>(null),
        });

        Assert.Equal(["afc_box", "effective_from", "exemption_type", "is_active", "is_bezugsteuer", "is_input_tax_deductible", "name", "rate_percent", "rate_type"], Names(result));
    }

    [Fact]
    public async Task Validate_UpdateAcceptsValidFlagsAndNullableFields()
    {
        var result = await _validator.ValidateAsync(new SaveSwissVatTaxCodeCommand(Guid.NewGuid())
        {
            IsBezugsteuer = Some<bool?>(true),
            Description = Some<string?>(null),
            SssSectorCode = Some<string?>(null),
            EffectiveTo = Some<DateOnly?>(null),
            ExemptionType = Some<string?>("out_of_scope"),
        });

        Assert.True(result.IsValid);
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveSwissVatTaxCodeCommand Valid() => new()
    {
        Code = Some<string?>("S81"),
        Name = Some<string?>("Standard"),
        RateType = Some<string?>("standard"),
        RatePercent = Some<decimal?>(8.1m),
        AfcBox = Some<string?>("303"),
        EffectiveFrom = Some<DateOnly?>(new DateOnly(2024, 1, 1)),
    };

    private static IEnumerable<string> Names(ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
}
