// <copyright file="TaxPaymentValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Application.Translations;

namespace FatturaFacile.UnitTests.TaxPayments;

/// <summary>Tests the validators of the tax payment requests.</summary>
public sealed class TaxPaymentValidatorTests
{
    /// <summary>A new credit requires its fields and valid values.</summary>
    [Fact]
    public void SaveCredit_WithMissingAndInvalidValues_Fails()
    {
        var command = new SaveTaxCreditCommand
        {
            CreditYear = new(1999),
            CreditType = new("x"),
            Description = new(new string('a', 161)),
            AvailableFrom = new(new DateOnly(2026, 2, 1)),
            ExpiresOn = new(new DateOnly(2026, 1, 1)),
        };

        var fields = new SaveTaxCreditCommandValidator().Validate(command).Errors.Select(e => e.PropertyName).ToList();

        Assert.Equal(
            ["tax_code", "original_amount", "credit_type", "description", "credit_year", "expires_on"],
            fields);
    }

    /// <summary>Amounts must be positive and bounded.</summary>
    /// <param name="amount">The amount.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1_000_000_000_000)]
    public void SaveCredit_WithInvalidAmount_Fails(long amount)
    {
        var command = new SaveTaxCreditCommand { Id = Guid.NewGuid(), OriginalAmount = new(amount) };

        var error = Assert.Single(new SaveTaxCreditCommandValidator().Validate(command).Errors);

        Assert.Equal("original_amount", error.PropertyName);
    }

    /// <summary>A new delegation requires a date and between 1 and 200 lines.</summary>
    [Fact]
    public void SaveF24_WithoutDateOrLines_Fails()
    {
        var validator = new SaveTaxF24CommandValidator();

        var missing = validator.Validate(new SaveTaxF24Command()).Errors.Select(e => e.PropertyName);
        var empty = validator.Validate(new SaveTaxF24Command { Id = Guid.NewGuid(), Lines = new([]) }).Errors.Select(e => e.PropertyName);
        var line = validator.Validate(new SaveTaxF24Command { Id = Guid.NewGuid(), Lines = new([new TaxF24LineInput()]) }).Errors.Select(e => e.PropertyName);

        Assert.Equal(["payment_due_date", "lines"], missing);
        Assert.Equal(["lines"], empty);
        Assert.Equal(["lines.0.section", "lines.0.tax_code"], line);
    }

    /// <summary>The profile rejects unknown countries and cantons of the wrong length.</summary>
    [Fact]
    public void SaveProfile_WithInvalidValues_Fails()
    {
        var command = new SaveTaxpayerProfileCommand { Country = new("DE"), CantonCode = new("ZHH") };

        var fields = new SaveTaxpayerProfileCommandValidator().Validate(command).Errors.Select(e => e.PropertyName);

        Assert.Equal(["country", "canton_code"], fields);
    }

    /// <summary>The list and drawer dates use the Y-m-d format.</summary>
    [Fact]
    public void Queries_WithInvalidDates_Fail()
    {
        Assert.False(new GetTaxCreditDrawerQueryValidator().Validate(new GetTaxCreditDrawerQuery("today")).IsValid);
        Assert.True(new GetTaxCreditDrawerQueryValidator().Validate(new GetTaxCreditDrawerQuery(null)).IsValid);
    }
}
