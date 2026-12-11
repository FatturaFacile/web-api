// <copyright file="LotRecallCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Traceability;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class LotRecallCsvWriterTests
{
    [Fact]
    public void Write_StartsWithTheByteOrderMark_AndQuotesWhatNeedsIt()
    {
        var csv = LotRecallCsvWriter.Write(Report([], []));
        var lines = csv.Split('\n');

        Assert.StartsWith("\uFEFF\"REGULATORY RECALL DOSSIER\",LOT-1,\"Generated At\",2026-03-04T05:06:07Z", csv, StringComparison.Ordinal);
        Assert.Equal("SKU,SKU-1,Item,\"Flour, \"\"00\"\"\",\"Compliance Status\",released", lines[1]);
        Assert.Equal("\"Block Reason\",,Supplier,,\"CoA Reference\",", lines[2]);
        Assert.Equal(string.Empty, lines[3]);
        Assert.Equal("\"KPI SUMMARY\"", lines[4]);
        Assert.Equal("1.0000,2.0000,3.0000,4.0000,5.0000,6.0000,3,4", lines[6]);
    }

    [Fact]
    public void Write_ListsTheDeliveriesAndTheWarehouseStock()
    {
        var delivery = new LotRecallDeliveryDto(Guid.CreateVersion7(), "ACME", "IT123", "a@b.test", Guid.CreateVersion7(), "DDT-9", new DateOnly(2026, 2, 1), "issued", null, "INV-1", new DateOnly(2026, 2, 3), Guid.CreateVersion7(), "LOT-1", [], "SKU-1", "Flour", 2.5m);
        var stock = new LotRecallStockRowDto(Guid.CreateVersion7(), "WH", "Main", Guid.CreateVersion7(), "BIN-1", "B1", "standard", 10m, 2m, 8m);
        var anonymous = new LotRecallStockRowDto(Guid.NewGuid(), null, null, Guid.CreateVersion7(), "BIN-2", null, null, 1m, 0m, 1m);
        var rows = new[]
        {
            new LotRecallBreakdownRowDto(Guid.CreateVersion7(), "LOT-1", "SKU-1", "Flour", "released", stock),
            new LotRecallBreakdownRowDto(Guid.CreateVersion7(), "LOT-2", null, null, "blocked", anonymous),
        };

        var csv = LotRecallCsvWriter.Write(Report([delivery], rows));

        Assert.Contains("ACME,IT123,a@b.test,DDT-9,2026-02-01,INV-1,2026-02-03,LOT-1,SKU-1,Flour,2.5000", csv, StringComparison.Ordinal);
        Assert.Contains("LOT-1,SKU-1,Flour,released,Main,B1,10.0000,2.0000,8.0000", csv, StringComparison.Ordinal);
        Assert.Contains("LOT-2,,,blocked,", csv, StringComparison.Ordinal);
        Assert.Contains(",BIN-2,1.0000,0.0000,1.0000", csv, StringComparison.Ordinal);
    }

    [Fact]
    public void Write_RequiresAReport() => Assert.Throws<ArgumentNullException>(() => LotRecallCsvWriter.Write(null!));

    private static LotRecallReportDto Report(IReadOnlyList<LotRecallDeliveryDto> deliveries, IReadOnlyList<LotRecallBreakdownRowDto> breakdown) =>
        new(
            Guid.CreateVersion7(),
            "LOT-1",
            "SKU-1",
            "Flour, \"00\"",
            null,
            null,
            false,
            "released",
            null,
            null,
            new DateTime(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc),
            [],
            [],
            new LotRecallTotalsDto(0, 0m, 0m),
            new LotRecallKpisDto(1m, 2m, 3m, 4m, 5m, 6m, 7m, 1, 2, 3, 4, 5),
            breakdown,
            deliveries,
            []);
}
