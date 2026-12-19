// <copyright file="PrintDesignerRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The pure rules of the print designer: expressions, bindings, geometry, layout diff, schema and locale.</summary>
public sealed class PrintDesignerRulesTests
{
    [Fact]
    public void Expression_ListsThePathsItReads()
    {
        var parser = new PrintExpressionParser();

        var paths = parser.Paths("round(Document.Total * 2, 2) + max(Document.Net, Document.Vat)");

        Assert.Contains("Document.Total", paths);
        Assert.Contains("Document.Net", paths);
        Assert.Contains("Document.Vat", paths);
    }

    [Theory]
    [InlineData("Document.Total +")]
    [InlineData("unknown(Document.Total)")]
    [InlineData("abs(")]
    [InlineData("(1 + 2")]
    public void Expression_RefusesBrokenSyntax(string expression)
    {
        var parser = new PrintExpressionParser();

        _ = Assert.Throws<PrintExpressionException>(() => parser.Paths(expression));
    }

    [Fact]
    public void BindingText_StripsBracesAndFindsDistinctPlaceholders()
    {
        Assert.Equal("Document.Number", PrintBindingText.Strip("  {{ Document.Number }} "));
        Assert.Equal("Document.Number", PrintBindingText.Strip("Document.Number"));
        Assert.Equal(["A.b", "C.d"], PrintBindingText.Bindings("x {{A.b}} y {{ C.d }} {{A.b}}"));
        Assert.Empty(PrintBindingText.Bindings("plain"));
    }

    [Fact]
    public void BindingCatalog_ExposesPathsAndTranslationKeys()
    {
        Assert.NotEmpty(PrintBindingCatalog.Definitions);
        Assert.Contains("Document.Number", PrintBindingCatalog.Paths);
        Assert.NotEmpty(PrintBindingCatalog.Categories);
        Assert.False(string.IsNullOrEmpty(PrintBindingCatalog.TranslationKey("Document.Number")));
    }

    [Fact]
    public void PageSizes_SwapOnLandscapeAndHonourCustomDimensions()
    {
        Assert.Equal((210d, 297d), PrintPageSizes.DimensionsMm(PrintPageSizes.A4, PrintOrientations.Portrait));
        Assert.Equal((297d, 210d), PrintPageSizes.DimensionsMm(PrintPageSizes.A4, PrintOrientations.Landscape));
        Assert.Equal((148d, 210d), PrintPageSizes.DimensionsMm(PrintPageSizes.A5, PrintOrientations.Portrait));
        Assert.Equal((80d, PrintPageSizes.ThermalDefaultHeightMm), PrintPageSizes.DimensionsMm(PrintPageSizes.Thermal80Mm, PrintOrientations.Portrait));
        Assert.Equal((60d, 40d), PrintPageSizes.DimensionsMm(PrintPageSizes.CustomLabel, PrintOrientations.Portrait, 60d, 40d));
        Assert.Equal((100d, 150d), PrintPageSizes.DimensionsMm(PrintPageSizes.CustomLabel, PrintOrientations.Portrait));
    }

    [Fact]
    public void PageGeometry_KnowsWhenItIsAPortraitA4()
    {
        Assert.True(PrintPageGeometry.Of(PrintPageSizes.A4, PrintOrientations.Portrait).IsPortraitA4);
        Assert.False(PrintPageGeometry.Of(PrintPageSizes.A4, PrintOrientations.Landscape).IsPortraitA4);
        Assert.False(PrintPageGeometry.Of(PrintPageSizes.A5, PrintOrientations.Portrait).IsPortraitA4);
    }

    [Fact]
    public void LayoutDiff_CountsAddedRemovedAndChangedElements()
    {
        using var before = JsonDocument.Parse("{\"elements\":[{\"id\":\"a\",\"x\":1},{\"id\":\"b\",\"x\":2}]}");
        using var after = JsonDocument.Parse("{\"elements\":[{\"id\":\"a\",\"x\":5},{\"id\":\"c\",\"x\":2}]}");

        var counts = PrintLayoutDiff.Counts(before.RootElement, after.RootElement);
        var fresh = PrintLayoutDiff.Counts(null, after.RootElement);

        Assert.Equal(1, counts.Added);
        Assert.Equal(1, counts.Removed);
        Assert.Equal(1, counts.Changed);
        Assert.Equal(2, fresh.Added);
        Assert.Equal(0, fresh.Removed);
    }

    [Fact]
    public void SchemaValidator_AcceptsASimpleLayout_AndFlagsUnknownBindings()
    {
        var validator = new PrintLayoutSchemaValidator();
        var page = PrintPageGeometry.Of(PrintPageSizes.A4, PrintOrientations.Portrait);
        using var layout = JsonDocument.Parse("{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Document.Number}}\"}]}");
        using var unknown = JsonDocument.Parse("{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Nothing.Known}}\"}]}");

        var ok = validator.Validate(layout.RootElement, page, PrintBindingCatalog.Paths);
        var bad = validator.Validate(unknown.RootElement, page, PrintBindingCatalog.Paths);

        Assert.DoesNotContain(ok, violation => string.Equals(violation.Severity, PrintLayoutViolation.ErrorSeverity, StringComparison.Ordinal));
        Assert.NotEmpty(bad);
    }

    [Theory]
    [InlineData("de-CH", null, null, "de")]
    [InlineData(null, "FR_ch", null, "fr")]
    [InlineData(null, null, "GB", "en")]
    [InlineData(null, null, "AT", "de")]
    [InlineData(null, null, "MC", "fr")]
    [InlineData("xx", "yy", "CH", "it")]
    [InlineData(" ", null, null, "it")]
    public void RecipientLocale_FallsBackFromContactToDocumentToCountry(string? contact, string? document, string? country, string expected) =>
        Assert.Equal(expected, PrintRecipientLocale.Resolve(contact, document, country));

    [Fact]
    public void Violation_BuildsCodesAndMessageValues()
    {
        var violation = PrintLayoutViolation.Error("some_code", ("max", 3));

        Assert.Equal("some_code", violation.Code);
        Assert.Equal(PrintLayoutViolation.ErrorSeverity, violation.Severity);
        Assert.NotEmpty(violation.MessageValues());
    }
}
