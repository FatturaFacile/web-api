// <copyright file="GeneralLedgerCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GeneralLedgerCsvWriterTests
{
    [Fact]
    public void Write_WritesTheLinesAndTheTotals()
    {
        var day = new DateOnly(2026, 3, 5);
        var entries = new[]
        {
            CountryReturnHarness.Entry(day, "1100", 10m, 0m),
            CountryReturnHarness.Entry(day, "4000", 0m, 4.5m) with { Source = null },
        };

        var file = GeneralLedgerCsvWriter.Write(entries, GeneralLedgerDateFormats.European, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31));
        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(("text/csv", "general-ledger-2026-03-01-2026-03-31.csv"), (file.ContentType, file.FileName));
        Assert.Equal("date,entry_number,source,account_code,account_name,description,debit,credit", rows[0]);
        Assert.Equal("05/03/2026,\"JE-1100\",\"sales_invoice\",\"1100\",\"Account 1100\",\"Line \"\"x\"\"\",10.00,0.00", rows[1]);
        Assert.Equal("05/03/2026,\"JE-4000\",\"\",\"4000\",\"Account 4000\",\"Line \"\"x\"\"\",0.00,4.50", rows[2]);
        Assert.Equal("total,,,,,,10.00,4.50", rows[3]);
    }

    [Fact]
    public void Write_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => GeneralLedgerCsvWriter.Write(null!, null, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31)));
}
