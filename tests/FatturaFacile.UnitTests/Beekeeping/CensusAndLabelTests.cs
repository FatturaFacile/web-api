// <copyright file="CensusAndLabelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Domain.Beekeeping;

namespace FatturaFacile.UnitTests.Beekeeping;

/// <summary>
/// Unit tests of the census exports and the printable labels.
/// </summary>
public sealed class CensusAndLabelTests
{
    /// <summary>The CSV quotes and neutralises cells and the XML escapes them.</summary>
    [Fact]
    public void Exports_QuoteNeutralizeAndEscape()
    {
        var declaration = Declaration(new CensusApiaryDto(Guid.NewGuid(), "A1", "=Hill, \"north\" <&>", RegistryCode: null, "Town", ProvinceCanton: null, "stationary", Latitude: null, Longitude: null, 2, 1));

        var csv = Encoding.UTF8.GetString(CensusExport.Csv(declaration));
        var xml = Encoding.UTF8.GetString(CensusExport.Xml(declaration));

        Assert.StartsWith("census_year,country,apiary_code", csv, StringComparison.Ordinal);
        Assert.Contains("\"'=Hill, \"\"north\"\" <&>\"", csv, StringComparison.Ordinal);
        Assert.Contains("totalHives=\"2\"", xml, StringComparison.Ordinal);
        Assert.Contains("&lt;&amp;&gt;", xml, StringComparison.Ordinal);
    }

    /// <summary>A declaration is in its window from the first to the last day, both included.</summary>
    [Fact]
    public void View_InWindowBoundaries()
    {
        var declaration = Declaration();

        Assert.True(CensusViews.Create(declaration, new DateOnly(2030, 11, 1)).InWindow);
        Assert.True(CensusViews.Create(declaration, new DateOnly(2030, 12, 31)).InWindow);
        Assert.False(CensusViews.Create(declaration, new DateOnly(2030, 10, 31)).InWindow);
    }

    /// <summary>The QR sheet starts a new page after a full one and prints an empty page without hives.</summary>
    [Fact]
    public void QrSheet_PaginatesAndAllowsNoHives()
    {
        var qr = new QrCodeMatrix(21);
        qr.Set(0, 0, dark: true);
        var labels = Enumerable.Range(0, BeekeepingLabelPdf.LabelsPerPage + 1).Select(i => new HiveLabel("H" + i.ToString(CultureInfo.InvariantCulture), "Stand (north)", qr)).ToList();

        var full = Encoding.Latin1.GetString(BeekeepingLabelPdf.QrSheet("Labels", labels));
        var empty = Encoding.Latin1.GetString(BeekeepingLabelPdf.QrSheet("Labels", []));
        var jar = Encoding.Latin1.GetString(BeekeepingLabelPdf.JarLabel(["Company", "Honey", "Lot: X"], qr));

        Assert.Contains("/Count 2", full, StringComparison.Ordinal);
        Assert.Contains("Stand \\(north\\)", full, StringComparison.Ordinal);
        Assert.Contains("/Count 1", empty, StringComparison.Ordinal);
        Assert.Contains("Lot: X", jar, StringComparison.Ordinal);
    }

    private static CensusDeclaration Declaration(params CensusApiaryDto[] apiaries) => new()
    {
        CensusYear = 2030,
        Country = "IT",
        WindowStart = new DateOnly(2030, 11, 1),
        WindowEnd = new DateOnly(2030, 12, 31),
        TotalHives = apiaries.Sum(a => a.Hives),
        SnapshotJson = JsonSerializer.Serialize(apiaries),
    };
}
