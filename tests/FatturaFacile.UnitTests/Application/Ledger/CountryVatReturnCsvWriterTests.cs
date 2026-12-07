// <copyright file="CountryVatReturnCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CountryVatReturnCsvWriterTests
{
    [Fact]
    public void Write_WritesTheBoxesAndTheTotals()
    {
        var vatReturn = new CountryVatReturnDto(
            "DE",
            "ustva",
            "2026-03-01",
            "2026-03-31",
            "EUR",
            [
                new CountryVatReturnBoxDto("81", "Taxable \"19\"", 19m, 800m, 152m),
                new CountryVatReturnBoxDto("83", "Remaining", null, null, 57m),
            ],
            152m,
            95m,
            0m,
            57m,
            0m,
            []);

        var file = CountryVatReturnCsvWriter.Write(vatReturn);
        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(("text/csv", "ustva-2026-03-01-2026-03-31.csv"), (file.ContentType, file.FileName));
        Assert.Equal("code,description,rate,base,amount", rows[0]);
        Assert.Equal("\"81\",\"Taxable \"\"19\"\"\",19.00,800.00,152.00", rows[1]);
        Assert.Equal("\"83\",\"Remaining\",,,57.00", rows[2]);
        Assert.Equal(["output_vat,,,,152.00", "input_vat,,,,95.00", "credit_brought_forward,,,,0.00", "payable,,,,57.00", "credit,,,,0.00"], rows.Skip(3));
    }

    [Fact]
    public void Write_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CountryVatReturnCsvWriter.Write(null!));
}
