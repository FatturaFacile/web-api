// <copyright file="SaveSwissVatConfigCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SwissVat.Setup;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.SwissVat.Setup;

public sealed class SaveSwissVatConfigCommandValidatorTests
{
    private readonly SaveSwissVatConfigCommandValidator _validator = new();

    [Fact]
    public async Task Validate_AcceptsTheThreeRequiredFields()
    {
        var result = await _validator.ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheThreeSettings()
    {
        var result = await _validator.ValidateAsync(new SaveSwissVatConfigCommand());

        Assert.Equal(["accounting_method", "consideration_basis", "reporting_frequency"], Names(result));
        Assert.Equal("The accounting method field is required.", result.Errors.First(e => string.Equals(e.PropertyName, "accounting_method", StringComparison.Ordinal)).ErrorMessage);
    }

    [Fact]
    public async Task Validate_RejectsValuesOutsideTheVocabularies()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            AccountingMethod = Some<string?>("x"),
            ConsiderationBasis = Some<string?>("x"),
            ReportingFrequency = Some<string?>("x"),
            RoundingMode = Some<string?>("x"),
        });

        Assert.Equal(["accounting_method", "consideration_basis", "reporting_frequency", "rounding_mode"], Names(result));
    }

    [Theory]
    [InlineData(0.09, "The sss rate primary field must be at least 0.1.")]
    [InlineData(10.01, "The sss rate primary field must not be greater than 10.")]
    public async Task Validate_RejectsAFlatRateOutsideTheRange(double rate, string message)
    {
        var result = await _validator.ValidateAsync(Valid() with { SssRatePrimary = Some<decimal?>(Math.Round((decimal)rate, 8, MidpointRounding.ToEven)) });

        Assert.Equal(message, Assert.Single(result.Errors).ErrorMessage);
    }

    [Fact]
    public async Task Validate_RejectsASecondaryRateOutsideTheRange()
    {
        var result = await _validator.ValidateAsync(Valid() with { SssRateSecondary = Some<decimal?>(11m) });

        Assert.Equal(["sss_rate_secondary"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTheBoundaryRatesAndNulls()
    {
        var edges = await _validator.ValidateAsync(Valid() with { SssRatePrimary = Some<decimal?>(0.1m), SssRateSecondary = Some<decimal?>(10m) });
        var nulls = await _validator.ValidateAsync(Valid() with { SssRatePrimary = Some<decimal?>(null), RoundingMode = Some<string?>(null), DefaultCurrency = Some<string?>(null), BezugsteuerThresholdChf = Some<decimal?>(null) });

        Assert.True(edges.IsValid);
        Assert.True(nulls.IsValid);
    }

    [Fact]
    public async Task Validate_RejectsTooLongTextsABadCurrencyAndANegativeThreshold()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            UidMwst = Some<string?>(new string('u', 33)),
            SssSectorPrimary = Some<string?>(new string('s', 121)),
            SssSectorSecondary = Some<string?>(new string('s', 121)),
            Canton = Some<string?>("ZURICH"),
            DefaultCurrency = Some<string?>("EU"),
            BezugsteuerThresholdChf = Some<decimal?>(-1m),
        });

        Assert.Equal(["bezugsteuer_threshold_chf", "canton", "default_currency", "sss_sector_primary", "sss_sector_secondary", "uid_mwst"], Names(result));
    }

    [Fact]
    public async Task Validate_AcceptsTheLongestTextsAndAZeroThreshold()
    {
        var result = await _validator.ValidateAsync(Valid() with
        {
            UidMwst = Some<string?>(new string('u', 32)),
            SssSectorPrimary = Some<string?>(new string('s', 120)),
            Canton = Some<string?>("ZH"),
            DefaultCurrency = Some<string?>("EUR"),
            BezugsteuerThresholdChf = Some<decimal?>(0m),
        });

        Assert.True(result.IsValid);
    }

    private static Optional<T> Some<T>(T value) => new(value);

    private static SaveSwissVatConfigCommand Valid() => new()
    {
        AccountingMethod = Some<string?>("effective"),
        ConsiderationBasis = Some<string?>("agreed"),
        ReportingFrequency = Some<string?>("quarterly"),
    };

    private static IEnumerable<string> Names(ValidationResult result) =>
        result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);
}
