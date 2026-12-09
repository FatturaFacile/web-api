// <copyright file="QuoteHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Sales.Quotes;

namespace FatturaFacile.UnitTests.Application.Sales.Quotes;

public sealed class QuoteHelpersTests
{
    private static readonly byte[] PngHeader = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    [Fact]
    public void Parse_ReadsAStoredSnapshotAndTreatsBlankAsNone()
    {
        Assert.Null(ConfigurationSnapshots.Parse(null));
        Assert.Null(ConfigurationSnapshots.Parse(" "));
        Assert.Equal(3, ConfigurationSnapshots.Parse(/*lang=json,strict*/ """{ "a": 3 }""")!.Value.GetProperty("a").GetInt32());
    }

    [Fact]
    public void Serialize_KeepsObjectsAndArraysAndDropsAnythingElse()
    {
        Assert.Null(ConfigurationSnapshots.Serialize(null));
        Assert.Null(ConfigurationSnapshots.Serialize(JsonElement.Parse("null")));
        Assert.Null(ConfigurationSnapshots.Serialize(JsonElement.Parse("5")));
        Assert.Equal(/*lang=json,strict*/ """{"a":1}""", ConfigurationSnapshots.Serialize(JsonElement.Parse("""{"a":1}""")));
        Assert.Equal("[1,2]", ConfigurationSnapshots.Serialize(JsonElement.Parse("[1,2]")));
    }

    [Fact]
    public void Redact_RemovesTheCostFiguresOfAnObjectSnapshot()
    {
        var snapshot = JsonElement.Parse("""{ "cost": 1, "costs": [2], "margin": 3, "color": "red" }""");

        var redacted = ConfigurationSnapshots.Redact(snapshot)!.Value;

        Assert.Equal("red", redacted.GetProperty("color").GetString());
        Assert.False(redacted.TryGetProperty("cost", out _));
        Assert.False(redacted.TryGetProperty("costs", out _));
        Assert.False(redacted.TryGetProperty("margin", out _));
    }

    [Fact]
    public void Redact_LeavesArraysAndMissingSnapshotsUntouched()
    {
        var array = JsonElement.Parse("[1,2]");

        Assert.Null(ConfigurationSnapshots.Redact(null));
        Assert.Equal("[1,2]", ConfigurationSnapshots.Redact(array)!.Value.GetRawText());
    }

    [Fact]
    public void PngSignature_AcceptsABase64PngWithOrWithoutTheDataUriPrefix()
    {
        var base64 = Convert.ToBase64String([.. PngHeader, 1, 2, 3]);

        Assert.True(PngSignature.IsValid(base64));
        Assert.True(PngSignature.IsValid("  data:image/png;base64," + base64 + " "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not base64 !!")]
    public void PngSignature_RejectsBlankAndMalformedValues(string? value) =>
        Assert.False(PngSignature.IsValid(value));

    [Fact]
    public void PngSignature_RejectsOtherImageTypes() =>
        Assert.False(PngSignature.IsValid(Convert.ToBase64String([0xFF, 0xD8, 0xFF, 0xE0, 0, 0, 0, 0, 0])));

    [Fact]
    public void PngSignature_EnforcesTheSizeCap()
    {
        var atLimit = new byte[PngSignature.MaxKilobytes * 1024];
        PngHeader.CopyTo(atLimit, 0);
        var overLimit = new byte[(PngSignature.MaxKilobytes * 1024) + 1];
        PngHeader.CopyTo(overLimit, 0);
        var wayOver = new string('A', (PngSignature.MaxKilobytes * 1024 * 2) + 8);

        Assert.True(PngSignature.IsValid(Convert.ToBase64String(atLimit)));
        Assert.False(PngSignature.IsValid(Convert.ToBase64String(overLimit)));
        Assert.False(PngSignature.IsValid(wayOver));
    }
}
