// <copyright file="CustomizerRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.LocalizationAdmin;

namespace FatturaFacile.UnitTests.Application.LocalizationAdmin;

/// <summary>The pure rules of the terminology customizer.</summary>
public sealed class CustomizerRulesTests
{
    /// <summary>Statutory and locked texts are blocked, fiscal labels warn.</summary>
    /// <param name="key">The key.</param>
    /// <param name="locked">The lock.</param>
    /// <param name="mode">The expected mode.</param>
    [Theory]
    [InlineData("statutory.ch.notice", false, "BLOCK")]
    [InlineData("SALES.TITLE", true, "BLOCK")]
    [InlineData("SALES.QR_BILL_TITLE", false, "WARN")]
    [InlineData("INV.NATURA", false, "WARN")]
    [InlineData("SALES.TITLE", false, null)]
    public void Protection_Decides(string key, bool locked, string? mode) =>
        Assert.Equal(mode, TranslationProtection.Decide(key, locked).Mode);

    /// <summary>Placeholders of the system text are kept.</summary>
    /// <param name="source">The system text.</param>
    /// <param name="candidate">The company text.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("Hello {name}", "Ciao {name}", true)]
    [InlineData("Hello {{name}}", "Ciao", false)]
    [InlineData("Saved :count rows", "Saved :count", true)]
    [InlineData("Saved :count rows", "Saved", false)]
    [InlineData("{n, plural, one {# row} other {# rows}}", "{n, plural, one {# riga} other {# righe}}", true)]
    [InlineData("{n, plural, one {# row} other {# rows}}", "{n}", false)]
    [InlineData("At 10:30", "At 10:30", true)]
    [InlineData("A {x}", "A {x} {y}", false)]
    [InlineData("A {x}", "A {x", false)]
    public void Placeholders_Validate(string source, string candidate, bool valid) =>
        Assert.Equal(valid, PlaceholderValidator.Validate(source, candidate).Count == 0);

    /// <summary>A delta reports added, changed and removed texts since a known version.</summary>
    [Fact]
    public void Delta_TracksChanges()
    {
        var system = new Dictionary<string, string>(StringComparer.Ordinal) { ["a.b"] = "B", ["a.c"] = "C", ["a.d"] = "D" };
        var first = new Dictionary<string, string>(system, StringComparer.Ordinal) { ["a.b"] = "B1", ["a.c"] = "C1" };
        var second = new Dictionary<string, string>(system, StringComparer.Ordinal) { ["a.b"] = "B2", ["a.d"] = "D1" };
        var one = BundleDeltas.Build(previous: null, first, system, BundleVersions.Hash(first), 100);
        var two = BundleDeltas.Build(one, second, system, BundleVersions.Hash(second), 200);

        var delta = BundleDeltas.Delta(two, second, one.Version, sinceTime: null)!;

        Assert.Equal("D1", delta.Added["a.d"]);
        Assert.Equal("B2", delta.Updated["a.b"]);
        Assert.Equal(["a.c"], delta.Deleted);
        Assert.Null(BundleDeltas.Delta(two, second, "unknown", sinceTime: null));
        Assert.Null(BundleDeltas.Delta(two, second, sinceVersion: null, 50));
        Assert.NotNull(BundleDeltas.Delta(two, second, sinceVersion: null, 150));
        Assert.Same(two, BundleDeltas.Build(two, second, system, two.Version, 300));
    }

    /// <summary>Every export format imports back.</summary>
    /// <param name="format">The format.</param>
    [Theory]
    [InlineData("json")]
    [InlineData("csv")]
    [InlineData("xliff")]
    [InlineData("xliff2")]
    public void Files_RoundTrip(string format)
    {
        OverrideFileRow[] rows = [new("de-CH", "a.b", "a", "Source", "=Ziel; \"x\"")];
        var content = format switch
        {
            "json" => OverrideFileWriter.Json(Guid.NewGuid(), DateTime.UnixEpoch, rows),
            "csv" => OverrideFileWriter.Csv(rows),
            "xliff2" => OverrideFileWriter.Xliff("2.0", "de-CH", rows),
            _ => OverrideFileWriter.Xliff("1.2", "de-CH", rows),
        };

        var item = Assert.Single(OverrideFileParser.Parse(string.Equals(format, "xliff2", StringComparison.Ordinal) ? "xliff" : format, content));

        Assert.Equal(new OverrideItem("a.b", "de-CH", "=Ziel; \"x\""), item);
    }

    /// <summary>Entity declarations and malformed files are refused.</summary>
    /// <param name="format">The format.</param>
    /// <param name="content">The content.</param>
    [Theory]
    [InlineData("xliff", "<!DOCTYPE x [<!ENTITY a \"b\">]><xliff/>")]
    [InlineData("json", "{")]
    [InlineData("csv", "a,b\n1,2\n")]
    public void Files_RefuseInvalidContent(string format, string content) =>
        Assert.Throws<RequestValidationException>(() => OverrideFileParser.Parse(format, Encoding.UTF8.GetBytes(content)));

    /// <summary>The presets cover the five locales and keep statutory texts out.</summary>
    [Fact]
    public void Presets_AreComplete()
    {
        Assert.Equal(4, TerminologyPresets.All.Count);
        Assert.All(TerminologyPresets.All, p =>
        {
            Assert.Equal(5, p.Dictionaries.Count);
            Assert.All(p.Dictionaries.Values.SelectMany(d => d.Keys), k => Assert.Null(TranslationProtection.Decide(k, isLocked: false).Mode));
        });
        Assert.NotNull(TerminologyPresets.Find("legal_157"));
        Assert.Null(TerminologyPresets.Find("none"));
    }
}
