// <copyright file="RunFxRevaluationCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.FxRevaluations;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class RunFxRevaluationCommandValidatorTests
{
    private readonly RunFxRevaluationCommandValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("USD")]
    [InlineData("eur")]
    public async Task Validate_AcceptsNoCurrencyOrAThreeLetterCode(string? currency) =>
        Assert.True((await _validator.ValidateAsync(new RunFxRevaluationCommand { RevaluationDate = new DateOnly(2026, 12, 31), Currency = currency })).IsValid);

    [Fact]
    public async Task Validate_RequiresTheDate()
    {
        var result = await _validator.ValidateAsync(new RunFxRevaluationCommand());

        var error = Assert.Single(result.Errors);
        Assert.Equal(("revaluation_date", "The revaluation date field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Theory]
    [InlineData("US", "The currency field must be 3 characters.")]
    [InlineData("USDD", "The currency field must be 3 characters.")]
    [InlineData("U$D", "The currency field must only contain letters.")]
    [InlineData("123", "The currency field must only contain letters.")]
    public async Task Validate_RejectsACurrencyThatIsNotThreeLetters(string currency, string message)
    {
        var result = await _validator.ValidateAsync(new RunFxRevaluationCommand { RevaluationDate = new DateOnly(2026, 12, 31), Currency = currency });

        var error = Assert.Single(result.Errors);
        Assert.Equal(("currency", message), (error.PropertyName, error.ErrorMessage));
    }
}
