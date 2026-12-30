// <copyright file="GetPaymentScheduleQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PaymentTerms;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.UnitTests.Application.Catalog.PaymentTerms;

public sealed class GetPaymentScheduleQueryValidatorTests
{
    private readonly GetPaymentScheduleQueryValidator _validator = new();

    [Fact]
    public void Amount_Positive_Passes() =>
        Assert.True(_validator.Validate(new GetPaymentScheduleQuery(Guid.NewGuid()) { Amount = new Optional<decimal?>(0.01m) }).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    public void Amount_IsRequired(bool supplied, double? amount)
    {
        var query = new GetPaymentScheduleQuery(Guid.NewGuid()) { Amount = supplied ? new Optional<decimal?>((decimal?)amount) : default };

        var result = _validator.Validate(query);

        Assert.Equal(["amount"], result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Amount_MustBeGreaterThanZero(double amount)
    {
        var result = _validator.Validate(new GetPaymentScheduleQuery(Guid.NewGuid()) { Amount = new Optional<decimal?>(Math.Round((decimal)amount, 8, MidpointRounding.ToEven)) });

        var error = Assert.Single(result.Errors);
        Assert.Equal("amount", error.PropertyName);
    }
}
