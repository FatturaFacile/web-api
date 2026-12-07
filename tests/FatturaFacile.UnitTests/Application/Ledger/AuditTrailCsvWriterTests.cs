// <copyright file="AuditTrailCsvWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.AuditTrail;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AuditTrailCsvWriterTests
{
    private static readonly DateOnly From = new(2026, 1, 1);
    private static readonly DateOnly To = new(2026, 12, 31);

    [Fact]
    public void FileName_NamesTheRange() =>
        Assert.Equal("audit-trail-2026-01-01-2026-12-31.csv", AuditTrailCsvWriter.FileName(From, To));

    [Fact]
    public void Write_WithoutRowsHasOnlyTheHeaderWithAByteOrderMark()
    {
        var file = AuditTrailCsvWriter.Write([], From, To);

        Assert.Equal(Encoding.UTF8.GetPreamble(), file.Content.ToArray().Take(3));
        Assert.Equal(("text/csv; charset=UTF-8", "audit-trail-2026-01-01-2026-12-31.csv"), (file.ContentType, file.FileName));
        Assert.Equal(
            "\"occurred_at\";\"event\";\"user_id\";\"journal_entry_id\";\"entry_number\";\"journal_number\";\"journal_type\";\"status\";\"description\";\"amount\"\r\n",
            Text(file.Content.ToArray()));
    }

    [Fact]
    public void Write_QuotesEveryCellUsesDecimalCommasAndNeutralizesFormulas()
    {
        var (user, entry) = (Guid.NewGuid(), Guid.NewGuid());
        var rows = new[]
        {
            new AuditTrailRowDto("2026-03-10T08:00:00+00:00", "posted", user, entry, "JE-1", 7, "standard", "posted", "=SUM(A1) \"quoted\"", "12.5000"),
            new AuditTrailRowDto("2026-03-10T09:00:00+00:00", "created", null, entry, "JE-2", null, "standard", "draft", "Plain", "1.0000"),
        };

        var lines = Text(AuditTrailCsvWriter.Write(rows, From, To).Content.ToArray()).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lines.Length);
        Assert.Equal($"\"2026-03-10T08:00:00+00:00\";\"posted\";\"{user}\";\"{entry}\";\"JE-1\";\"7\";\"standard\";\"posted\";\"'=SUM(A1) \"\"quoted\"\"\";\"12,5000\"", lines[1]);
        Assert.Equal($"\"2026-03-10T09:00:00+00:00\";\"created\";\"\";\"{entry}\";\"JE-2\";\"\";\"standard\";\"draft\";\"Plain\";\"1,0000\"", lines[2]);
    }

    [Fact]
    public void Write_RejectsNullRows() =>
        Assert.Throws<ArgumentNullException>(() => AuditTrailCsvWriter.Write(null!, From, To));

    private static string Text(byte[] bytes) => Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
}
