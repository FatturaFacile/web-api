// <copyright file="DatevWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.CountryReturns;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class DatevWriterTests
{
    [Theory]
    [InlineData("1100", 4, "1100")]
    [InlineData("11", 4, "1100")]
    [InlineData("1100", 6, "110000")]
    [InlineData("11.002", 4, "1100")]
    [InlineData("AB-12", 5, "12000")]
    [InlineData("", 4, "0000")]
    public void AccountNumber_KeepsTheDigitsAndFillsOrCutsToTheLength(string code, int length, string expected) =>
        Assert.Equal(expected, DatevWriter.AccountNumber(code, length));

    [Fact]
    public void AccountNumber_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => DatevWriter.AccountNumber(null!, 4));

    [Fact]
    public void Write_OfNoJournalsWritesTheHeaderAndTheColumnNames()
    {
        var header = new DatevHeader(4711, 22, 5, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc), "EUR");

        var file = DatevWriter.Write(header, [], Array.Empty<JournalLine>().ToLookup(l => l.JournalEntryId), new Dictionary<Guid, LedgerAccount>());
        var rows = Encoding.Latin1.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(("text/csv; charset=ISO-8859-1", "EXTF_Buchungsstapel_20260301_20260331.csv"), (file.ContentType, file.FileName));
        Assert.Equal(2, rows.Length);
        Assert.Equal("\"EXTF\";510;21;\"Buchungsstapel\";12;20270115100000000;;\"FF\";\"\";\"\";4711;22;20260101;5;20260301;20260331;\"\";\"\";1;0;0;\"EUR\"", rows[0]);
        Assert.StartsWith("Umsatz (ohne Soll/Haben-Kz);Soll/Haben-Kennzeichen;WKZ Umsatz;", rows[1], StringComparison.Ordinal);
        Assert.EndsWith(";Buchungstext", rows[1], StringComparison.Ordinal);
    }

    [Fact]
    public void Write_RejectsNullArguments()
    {
        var header = new DatevHeader(1, 1, 4, new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), DateTime.UtcNow, "EUR");
        var lookup = Array.Empty<JournalLine>().ToLookup(l => l.JournalEntryId);
        var accounts = new Dictionary<Guid, LedgerAccount>();

        Assert.Throws<ArgumentNullException>(() => DatevWriter.Write(null!, [], lookup, accounts));
        Assert.Throws<ArgumentNullException>(() => DatevWriter.Write(header, null!, lookup, accounts));
        Assert.Throws<ArgumentNullException>(() => DatevWriter.Write(header, [], null!, accounts));
        Assert.Throws<ArgumentNullException>(() => DatevWriter.Write(header, [], lookup, null!));
    }
}
