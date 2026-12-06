// <copyright file="ReopenFiscalYearCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FiscalYears;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ReopenFiscalYearCommandValidatorTests
{
    private static readonly ReopenFiscalYearCommandValidator Validator = new();

    [Theory]
    [InlineData("abc")]
    [InlineData("Audit adjustments")]
    public async Task Validate_AcceptsAReasonOfThreeToFiveHundredCharacters(string reason)
    {
        var result = await Validator.ValidateAsync(Command(reason));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_AcceptsTheLongestReason()
    {
        var result = await Validator.ValidateAsync(Command(new string('r', 500)));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheReason()
    {
        var result = await Validator.ValidateAsync(new ReopenFiscalYearCommand(Guid.NewGuid()));

        var error = Assert.Single(result.Errors);
        Assert.Equal(("reason", "The reason field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task Validate_RejectsATooShortReason()
    {
        var result = await Validator.ValidateAsync(Command("ab"));

        var error = Assert.Single(result.Errors);
        Assert.Equal(("reason", "The reason field must be at least 3 characters."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public async Task Validate_RejectsATooLongReason()
    {
        var result = await Validator.ValidateAsync(Command(new string('r', 501)));

        var error = Assert.Single(result.Errors);
        Assert.Equal(("reason", "The reason field must not be greater than 500 characters."), (error.PropertyName, error.ErrorMessage));
    }

    private static ReopenFiscalYearCommand Command(string reason) => new(Guid.NewGuid()) { Reason = new Optional<string?>(reason) };
}
