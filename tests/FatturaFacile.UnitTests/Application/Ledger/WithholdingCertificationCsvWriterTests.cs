// <copyright file="WithholdingCertificationCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class WithholdingCertificationCsvWriterTests
{
    private static readonly Guid SupplierA = new(10, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
    private static readonly Guid SupplierB = new(11, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

    [Fact]
    public void Write_AddsUpTheLinesBySupplierTypeAndReason()
    {
        var file = WithholdingCertificationCsvWriter.Write(
            2026,
            [Line(SupplierB, "RT01", "A", 100m), Line(SupplierA, "RT01", "A", 200m), Line(SupplierA, "RT01", "A", 50m), Line(SupplierA, "RT01", null, 10m), Line(SupplierA, "RT03", "A", 5m)]);

        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(("text/csv", "withholding-certification-2026.csv"), (file.ContentType, file.FileName));
        Assert.Equal("year,supplier_id,withholding_type,reason,payments,gross_paid,taxable_amount,withheld_amount", rows[0]);
        Assert.Equal(
            [
                "2026,0000000a-0000-0000-0000-000000000000,RT01,,1,12.00,10.00,10.00",
                "2026,0000000a-0000-0000-0000-000000000000,RT01,A,2,300.00,250.00,250.00",
                "2026,0000000a-0000-0000-0000-000000000000,RT03,A,1,6.00,5.00,5.00",
                "2026,0000000b-0000-0000-0000-000000000000,RT01,A,1,120.00,100.00,100.00",
            ],
            rows[1..]);
    }

    [Fact]
    public void Write_NoLinesGivesOnlyTheHeader()
    {
        var file = WithholdingCertificationCsvWriter.Write(2025, []);

        Assert.Single(Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries));
    }

    [Fact]
    public void Write_RejectsMissingLines() =>
        Assert.Throws<ArgumentNullException>(() => WithholdingCertificationCsvWriter.Write(2026, null!));

    private static WithholdingSettlementLine Line(Guid supplier, string type, string? reason, decimal withheld) =>
        new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), supplier, "FT-1", new DateOnly(2026, 3, 10), type, new WithholdingLineAmounts(reason, "1040", withheld * 1.2m, withheld * 1m, 20m, withheld, DetailAssumed: false));
}
