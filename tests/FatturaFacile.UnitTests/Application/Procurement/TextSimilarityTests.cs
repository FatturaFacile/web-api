// <copyright file="TextSimilarityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.InvoiceMatching;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class TextSimilarityTests
{
    [Fact]
    public void Percent_OfEqualTexts_IsOneHundred() => Assert.Equal(100d, TextSimilarity.Percent("steel bolt", "steel bolt"));

    [Fact]
    public void Percent_OfDisjointTexts_IsZero() => Assert.Equal(0d, TextSimilarity.Percent("abc", "xyz"));

    [Fact]
    public void Percent_OfEmptyTexts_IsZero()
    {
        Assert.Equal(0d, TextSimilarity.Percent(string.Empty, string.Empty));
        Assert.Equal(0d, TextSimilarity.Percent("abc", string.Empty));
    }

    [Fact]
    public void Percent_FollowsPhpSimilarText() =>
        Assert.Equal(88.89d, Math.Round(TextSimilarity.Percent("World", "Word"), 2, MidpointRounding.AwayFromZero));

    [Fact]
    public void Percent_RejectsNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => TextSimilarity.Percent(null!, "a"));
        _ = Assert.Throws<ArgumentNullException>(() => TextSimilarity.Percent("a", null!));
    }
}
