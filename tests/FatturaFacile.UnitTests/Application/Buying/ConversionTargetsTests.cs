// <copyright file="ConversionTargetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class ConversionTargetsTests
{
    [Theory]
    [InlineData("rfq", true)]
    [InlineData("po", true)]
    [InlineData("PO", false)]
    [InlineData("order", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void IsKnown_AcceptsExactlyRfqAndPo(string? value, bool expected) =>
        Assert.Equal(expected, ConversionTargets.IsKnown(value));
}
