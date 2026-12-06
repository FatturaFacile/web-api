// <copyright file="UnrealisedGainTreatmentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Domain.Ledger;

public sealed class UnrealisedGainTreatmentsTests
{
    [Fact]
    public void All_ListsTheThreeTreatments() =>
        Assert.Equal(["provision", "suppress", "recognise"], UnrealisedGainTreatments.All);

    [Theory]
    [InlineData("provision", true)]
    [InlineData("suppress", true)]
    [InlineData("recognise", true)]
    [InlineData("later", false)]
    [InlineData(null, false)]
    public void IsValid_RecognisesTheTreatments(string? value, bool expected) =>
        Assert.Equal(expected, UnrealisedGainTreatments.IsValid(value));
}
