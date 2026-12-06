// <copyright file="EvaluationWeightsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Domain.Buying.Rfqs;

public sealed class EvaluationWeightsTests
{
    [Fact]
    public void Default_IsSixtyTwentyFiveFifteen() =>
        Assert.Equal(new EvaluationWeights(60, 25, 15, 0), EvaluationWeights.Default);

    [Theory]
    [InlineData(50, 20, 10, 20)]
    [InlineData(100, 0, 0, 0)]
    public void Create_AcceptsWeightsThatSumToOneHundred(int price, int lead, int rating, int payment)
    {
        var weights = EvaluationWeights.Create(price, lead, rating, payment);

        Assert.Equal(price, weights.PriceWeight);
        Assert.Equal(payment, weights.PaymentTermsWeight);
    }

    [Theory]
    [InlineData(50, 20, 10, 10)]
    [InlineData(101, -1, 0, 0)]
    public void Create_RejectsWeightsThatAreOutOfRangeOrDoNotSumToOneHundred(int price, int lead, int rating, int payment)
    {
        var exception = Assert.Throws<BusinessRuleViolationException>(() => EvaluationWeights.Create(price, lead, rating, payment));

        Assert.Equal(EvaluationWeights.InvalidCode, exception.Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("{}")]
    public void FromJson_FallsBackToTheDefault(string? json) =>
        Assert.Equal(EvaluationWeights.Default, EvaluationWeights.FromJson(json));

    [Fact]
    public void ToJson_AndFromJson_RoundTrip()
    {
        var weights = EvaluationWeights.Create(40, 30, 20, 10);

        var restored = EvaluationWeights.FromJson(weights.ToJson());

        Assert.Equal(weights, restored);
        Assert.Equal(40, weights.ToMap()["price_weight"]);
    }
}
