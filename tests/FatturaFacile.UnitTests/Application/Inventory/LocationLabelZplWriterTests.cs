// <copyright file="LocationLabelZplWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Labels;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class LocationLabelZplWriterTests
{
    [Fact]
    public void Write_DrawsOneLabelPerBin_WithThePathAndTheBarcode()
    {
        var zpl = LocationLabelZplWriter.Write([("WH-Z1-A1-R1-B1", "BIN^1~2\\3"), ("WH-Z1-A1-R1-B2", "BIN-2")], 100, 50);

        Assert.Equal(2, zpl.Split("^XA\n", StringSplitOptions.RemoveEmptyEntries).Length);
        Assert.Contains("^PW800\n^LL400\n^CI28\n", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO20,20^A0N,66,0^FDWH > Z1 > A1 > R1 > B1^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO20,120^BY2^BCN,120,Y,N,N^FDBIN123^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO600,40^BQN,2,4^FDQA,BIN123^FS", zpl, StringComparison.Ordinal);
        Assert.EndsWith("^XZ\n", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_ScalesTheLabelToItsSize()
    {
        var zpl = LocationLabelZplWriter.Write([("P", "B")], 50, 25);

        Assert.Contains("^PW400\n^LL200\n", zpl, StringComparison.Ordinal);
        Assert.Contains("^A0N,33,0", zpl, StringComparison.Ordinal);
        Assert.Contains("^BQN,2,3", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_RequiresItsLabels() => Assert.Throws<ArgumentNullException>(() => LocationLabelZplWriter.Write(null!, 100, 50));
}
