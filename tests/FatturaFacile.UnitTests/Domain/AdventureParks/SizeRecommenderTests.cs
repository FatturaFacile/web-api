// <copyright file="SizeRecommenderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.Domain.AdventureParks;

public sealed class SizeRecommenderTests
{
    [Theory]
    [InlineData(90, 12, "BABY")]
    [InlineData(110, 25, "BABY")]
    [InlineData(111, 25, "JUNIOR")]
    [InlineData(110, 26, "JUNIOR")]
    [InlineData(125, 28, "JUNIOR")]
    [InlineData(140, 45, "JUNIOR")]
    [InlineData(178, 75, "ADULT")]
    [InlineData(150, 101, "XL")]
    [InlineData(191, 70, "XL")]
    [InlineData(250, 400, "XL")]
    public void Recommend_TakesTheFirstSizeThatCoversBothMeasures(double height, double weight, string size) =>
        Assert.Equal(size, SizeRecommender.Recommend(Math.Round((decimal)height, 8, MidpointRounding.ToEven), Math.Round((decimal)weight, 8, MidpointRounding.ToEven)));
}
