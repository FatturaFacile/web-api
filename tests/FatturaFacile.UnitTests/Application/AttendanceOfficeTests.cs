// <copyright file="AttendanceOfficeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The kiosk tokens, the vocabularies and the file writers of the attendance office.</summary>
public sealed class AttendanceOfficeTests
{
    private static readonly string[] Headings = ["Day", "Note"];
    private static readonly string[] Columns = ["day", "note"];

    /// <summary>An issued token parses back to its site and matches only its own secret.</summary>
    [Fact]
    public void KioskTokens_IssueParseAndMatch()
    {
        var siteId = Guid.NewGuid();

        var (token, hash) = KioskTokens.Issue(siteId);

        Assert.True(KioskTokens.TryParse(token, out var parsed, out var secret));
        Assert.Equal(siteId, parsed);
        Assert.NotEqual(token, hash);
        Assert.Equal(hash, KioskTokens.Hash(secret));
        Assert.True(KioskTokens.Matches(hash, secret));
        Assert.False(KioskTokens.Matches(hash, secret + "x"));
        Assert.False(KioskTokens.Matches(null, secret));
        Assert.Throws<ArgumentNullException>(() => KioskTokens.Matches(hash, null!));
    }

    /// <summary>A token that is empty, without a dot or without a site id does not parse.</summary>
    /// <param name="token">The token.</param>
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("nodot")]
    [InlineData("not-a-guid.secret")]
    [InlineData("00000000-0000-0000-0000-000000000001.")]
    public void KioskTokens_RejectMalformedTokens(string? token) =>
        Assert.False(KioskTokens.TryParse(token, out _, out _));

    /// <summary>The history actions map to the actions of the attendance log and back.</summary>
    [Fact]
    public void AuditActions_MapBothWays()
    {
        Assert.Equal(AttAuditActions.Created, AttAuditActions.FromRecord(TimeAuditRecord.Created));
        Assert.Equal(AttAuditActions.Rectified, AttAuditActions.FromRecord(TimeAuditRecord.Amended));
        Assert.Equal(AttAuditActions.Approved, AttAuditActions.FromRecord("Approved"));
        Assert.Equal(AttAuditActions.Rejected, AttAuditActions.FromRecord("Rejected"));
        Assert.Single(AttAuditActions.ToRecords(AttAuditActions.Created));
        Assert.Single(AttAuditActions.ToRecords(AttAuditActions.Approved));
        Assert.Single(AttAuditActions.ToRecords(AttAuditActions.Rejected));
        Assert.Equal(3, AttAuditActions.ToRecords(AttAuditActions.Rectified).Count);
        Assert.Equal(4, AttAuditActions.All.Count);
        Assert.Equal(3, AttAuditActions.EntityTypes.Count);
    }

    /// <summary>The tracking modes map to the recording modes and back.</summary>
    [Fact]
    public void TrackingModes_MapBothWays()
    {
        foreach (var mode in new[] { TimeRecordingMode.Detailed, TimeRecordingMode.Simplified, TimeRecordingMode.Waived })
        {
            Assert.Equal(mode, AttTrackingModes.ToMode(AttTrackingModes.FromMode(mode)));
        }

        Assert.Equal(3, AttTrackingModes.All.Count);
        Assert.Equal(TimeRecordingMode.Simplified, AttTrackingModes.ModeOfRegime(AttRecordingRegimes.SimplifiedArt73b));
        Assert.Equal(TimeRecordingMode.Waived, AttTrackingModes.ModeOfRegime(AttRecordingRegimes.WaiverArt73a));
        Assert.Equal(TimeRecordingMode.Detailed, AttTrackingModes.ModeOfRegime(null));
    }

    /// <summary>The last punch decides the presence state.</summary>
    [Fact]
    public void PresenceStates_FollowTheLastPunch()
    {
        Assert.Equal(AttPresenceStates.Working, AttPresenceStates.Of(ClockEventTypes.In));
        Assert.Equal(AttPresenceStates.Working, AttPresenceStates.Of(ClockEventTypes.BreakEnd));
        Assert.Equal(AttPresenceStates.Break, AttPresenceStates.Of(ClockEventTypes.BreakStart));
        Assert.Equal(AttPresenceStates.Out, AttPresenceStates.Of(ClockEventTypes.Out));
        Assert.Equal(AttPresenceStates.Out, AttPresenceStates.Of(null));
        Assert.Equal(3, AttPresenceStates.All.Count);
    }

    /// <summary>The export months and dates are parsed strictly.</summary>
    [Fact]
    public void ExportRules_ParseMonthsAndDates()
    {
        Assert.True(AttExportRules.TryMonth("2026-03", out var year, out var month));
        Assert.Equal((2026, 3), (year, month));
        Assert.False(AttExportRules.TryMonth("2026-13", out _, out _));
        Assert.False(AttExportRules.TryMonth("nope", out _, out _));
        Assert.False(AttExportRules.TryMonth(null, out _, out _));
        Assert.True(AttRules.TryDate("2026-03-05", out var day));
        // A day starts at midnight in the time zone of the company
        Assert.Equal(new DateTime(2026, 3, 4, 23, 0, 0, DateTimeKind.Utc), day);
        Assert.True(AttRules.TryDate("2026-03-05T10:00:00Z", out _));
        Assert.False(AttRules.TryDate("x", out _));
        Assert.False(AttRules.TryDate(null, out _));
    }

    /// <summary>The CSV escapes the cells and writes a header and a row per record.</summary>
    [Fact]
    public void CsvWriter_EscapesTheCells()
    {
        var text = Encoding.UTF8.GetString(AttCsvWriter.Write(Headings, Columns, Rows()));

        Assert.Contains("Day", text, StringComparison.Ordinal);
        Assert.Contains("\"a,b\"", text, StringComparison.Ordinal);
        Assert.Equal(string.Empty, AttCsvWriter.Cell(null));
        Assert.Equal("true", AttCsvWriter.Cell(true).ToLowerInvariant());
    }

    /// <summary>The workbook is a zip package with a worksheet.</summary>
    [Fact]
    public void XlsxWriter_WritesAWorkbook()
    {
        var bytes = AttXlsxWriter.Write(Headings, Columns, Rows());

        using var zip = new ZipArchive(new MemoryStream(bytes), ZipArchiveMode.Read);
        Assert.Contains(zip.Entries, e => e.FullName.Contains("sheet1", StringComparison.Ordinal));
    }

    /// <summary>The print view is a PDF document, also with long cells and no rows.</summary>
    [Fact]
    public void PdfWriter_WritesADocument()
    {
        var pdf = AttPdfWriter.Write("Title (1)", ["Period"], Headings, Columns, Rows());
        var empty = AttPdfWriter.Write("Empty", [], Headings, Columns, []);

        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(pdf, 0, 4), StringComparison.Ordinal);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString(empty, 0, 4), StringComparison.Ordinal);
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows() =>
    [
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["day"] = "2026-03-01", ["note"] = "a,b" },
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["day"] = "2026-03-02", ["note"] = new string('x', 300) },
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["day"] = null, ["note"] = 12.5m },
    ];
}
