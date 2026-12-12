// <copyright file="WmsLoadUnitLabelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Wms.LoadUnits;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// Tests of the load unit label renderers and the putaway scoring.
/// </summary>
public sealed class WmsLoadUnitLabelTests
{
    private static readonly LoadUnitLabelTexts Texts = new("Container", "Location", "Gross weight", "Seal");

    [Fact]
    public void Renderers_PrintTheUnit()
    {
        var label = new LoadUnitLabelPayload("123456789012345675", "PAL^1", "euro_pallet", "A-01", 12.5m, 10m, ["SKU x 2"], "S(1)");

        var zpl = LoadUnitLabelRenderer.Zpl(label, Texts);
        var html = LoadUnitLabelRenderer.Html(label, Texts);
        var pdf = Encoding.Latin1.GetString(LoadUnitLabelPdfWriter.Write(label, Texts));

        Assert.Contains("^FD>;>800123456789012345675^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("PAL 1", zpl, StringComparison.Ordinal);
        Assert.Contains("Gross weight: 12.500 kg", html, StringComparison.Ordinal);
        Assert.Contains("Seal: S(1)", html, StringComparison.Ordinal);
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.Contains("S\\(1\\)", pdf, StringComparison.Ordinal);
        Assert.Contains(" re f", pdf, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("A", "A", 1.0)]
    [InlineData("A", "B", 0.5)]
    [InlineData("A", "C", 0.0)]
    [InlineData(null, "A", 0.2)]
    public void Velocity_ComparesTheClasses(string? item, string bin, double expected) =>
        Assert.Equal(expected, LoadUnitPutawayScoring.Velocity(item, bin));

    [Fact]
    public void CapacityAndCloseness_AreRelative()
    {
        Assert.Equal(0.5, LoadUnitPutawayScoring.CapacityFit(null, null));
        Assert.Equal(0.25, LoadUnitPutawayScoring.CapacityFit(75, 10));
        Assert.Equal(0d, LoadUnitPutawayScoring.CapacityFit(null, 150));
        Assert.Equal(0.5, LoadUnitPutawayScoring.Closeness(5, 10));
        Assert.Equal(0d, LoadUnitPutawayScoring.Closeness(null, 10));
    }
}
