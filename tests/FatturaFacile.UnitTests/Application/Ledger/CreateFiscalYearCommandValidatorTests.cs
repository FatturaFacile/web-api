// <copyright file="CreateFiscalYearCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CreateFiscalYearCommandValidatorTests
{
    private static readonly CreateFiscalYearCommandValidator Validator = new();

    [Fact]
    public async Task Validate_AcceptsAYearCodeAndTwoOrderedDates()
    {
        var result = await Validator.ValidateAsync(Valid());

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheCodeAndTheDates()
    {
        var result = await Validator.ValidateAsync(new CreateFiscalYearCommand());

        Assert.Equal(["end_date", "start_date", "year_code"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The year code field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The start date field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The end date field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_RejectsATooLongCode()
    {
        var result = await Validator.ValidateAsync(Valid() with { YearCode = new Optional<string?>(new string('y', 21)) });

        var error = Assert.Single(result.Errors);
        Assert.Equal(("year_code", "The year code field must not be greater than 20 characters."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task Validate_AcceptsACodeOfTwentyCharacters()
    {
        var result = await Validator.ValidateAsync(Valid() with { YearCode = new Optional<string?>(new string('y', 20)) });

        Assert.True(result.IsValid);
    }

    [Theory]
    [InlineData(2026, 1, 1)]
    [InlineData(2025, 12, 31)]
    public async Task Validate_RejectsAnEndDateNotAfterTheStartDate(int year, int month, int day)
    {
        var result = await Validator.ValidateAsync(Valid() with { EndDate = new Optional<DateOnly?>(new DateOnly(year, month, day)) });

        var error = Assert.Single(result.Errors);
        Assert.Equal(("end_date", "The end date field must be a date after start date."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task Validate_RejectsAnEndDateWithoutAStartDate()
    {
        var result = await Validator.ValidateAsync(Valid() with { StartDate = default });

        Assert.Equal(["end_date", "start_date"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private static CreateFiscalYearCommand Valid() => new()
    {
        YearCode = new Optional<string?>("FY2026"),
        StartDate = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        EndDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)),
    };
}
