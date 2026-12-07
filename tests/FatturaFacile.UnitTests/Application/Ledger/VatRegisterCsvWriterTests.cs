// <copyright file="VatRegisterCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatRegisterCsvWriterTests
{
    [Fact]
    public void Write_ListsALinePerRowAndATotalsRow()
    {
        var register = new VatRegisterDto(
            [
                new VatRegisterLineDto(Guid.NewGuid(), "2026-03-15", "E1", 1, Guid.NewGuid(), "2200", "Sale \"A\"", null, 22m, "standard", 1000m, 220m),
                new VatRegisterLineDto(Guid.NewGuid(), "2026-03-16", "E2", 1, Guid.NewGuid(), "2200", "Exempt", null, null, null, -50m, 0m),
            ],
            new VatRegisterTotalsDto(2, 950m, 220m));

        var file = VatRegisterCsvWriter.Write("sales", register, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));

        var lines = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(("text/csv", "vat-register-sales-2026-03-01-2026-03-31.csv"), (file.ContentType, file.FileName));
        Assert.Equal(
            [
                "date,entry_number,account,description,vat_rate,taxable_amount,vat_amount",
                "2026-03-15,\"E1\",\"2200\",\"Sale \"\"A\"\"\",22.00,1000.00,220.00",
                "2026-03-16,\"E2\",\"2200\",\"Exempt\",,-50.00,0.00",
                "total,,,,,950.00,220.00",
            ],
            lines);
    }

    [Fact]
    public void Write_RefusesMissingArguments()
    {
        var register = new VatRegisterDto([], new VatRegisterTotalsDto(0, 0m, 0m));

        Assert.Throws<ArgumentNullException>(() => VatRegisterCsvWriter.Write(null!, register, default, default));
        Assert.Throws<ArgumentNullException>(() => VatRegisterCsvWriter.Write("sales", null!, default, default));
    }
}
