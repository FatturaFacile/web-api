// <copyright file="ContractTextDiffTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;

namespace FatturaFacile.UnitTests.Application.ContractAuthoring;

public sealed class ContractTextDiffTests
{
    [Fact]
    public void TwoEqualTexts_HaveOnlyEqualLines()
    {
        var lines = ContractTextDiff.Lines("a\nb", "a\nb");

        Assert.Equal(["equal:a", "equal:b"], Describe(lines));
    }

    [Fact]
    public void ALineThatChanges_IsRemovedAndAdded()
    {
        var lines = ContractTextDiff.Lines("one\ntwo\nthree", "one\n2\nthree");

        Assert.Equal(["equal:one", "removed:two", "added:2", "equal:three"], Describe(lines));
    }

    [Fact]
    public void AnAppendedAndADeletedLine_AreReported()
    {
        Assert.Equal(["equal:a", "added:b"], Describe(ContractTextDiff.Lines("a", "a\nb")));
        Assert.Equal(["equal:a", "removed:b"], Describe(ContractTextDiff.Lines("a\nb", "a")));
    }

    [Fact]
    public void AnEmptyText_HasNoLines()
    {
        Assert.Empty(ContractTextDiff.Lines(string.Empty, string.Empty));
        Assert.Equal(["added:x"], Describe(ContractTextDiff.Lines(string.Empty, "x")));
        Assert.Equal(["removed:x"], Describe(ContractTextDiff.Lines("x", string.Empty)));
    }

    [Fact]
    public void EveryKindOfLineBreak_SplitsTheText()
    {
        var lines = ContractTextDiff.Lines("a\r\nb\rc\nd", "a\nb\nc\nd");

        Assert.All(lines, line => Assert.Equal(ContractTextDiff.Equal, line.Type));
        Assert.Equal(4, lines.Count);
    }

    [Fact]
    public void ADiffNeedsBothTexts()
    {
        _ = Assert.Throws<ArgumentNullException>(() => ContractTextDiff.Lines(null!, "a"));
        _ = Assert.Throws<ArgumentNullException>(() => ContractTextDiff.Lines("a", null!));
    }

    private static string[] Describe(IReadOnlyList<ContractDiffLineDto> lines) => [.. lines.Select(l => l.Type + ":" + l.Text)];
}
