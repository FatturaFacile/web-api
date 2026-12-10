// <copyright file="AuditValidatorAndPackageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AuditLedger.Archive;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Application.AuditLedger.Exports;
using FatturaFacile.Application.AuditLedger.Search;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.AuditLedger;

public sealed class AuditValidatorAndPackageTests
{
    private static readonly SearchAuditEntriesQueryValidator SearchValidator = new();

    private static readonly CreateAuditExportCommandValidator ExportValidator = new();

    private static readonly ListAuditArchiveQueryValidator ArchiveValidator = new();

    [Fact]
    public void Search_AcceptsNoFiltersAndAValidWindow()
    {
        Assert.True(SearchValidator.Validate(Search()).IsValid);
        Assert.True(SearchValidator.Validate(Search(new AuditFilterInput("2026-01-01", "2026-12-31", "ada", "UPDATED", "Invoice", Guid.NewGuid().ToString(), "web", "crud", "2001:db8::1"), "abc", "200")).IsValid);
        Assert.True(SearchValidator.Validate(Search(new AuditFilterInput(From: "2026-01-01"))).IsValid);
        Assert.True(SearchValidator.Validate(Search(new AuditFilterInput("2025-12-31", "2026-12-31"))).IsValid);
    }

    [Fact]
    public void Search_RefusesBadDaysAndWindows()
    {
        Assert.Equal(["from"], Fields(SearchValidator.Validate(Search(new AuditFilterInput(From: "09/12/2026")))));
        Assert.Equal(["to"], Fields(SearchValidator.Validate(Search(new AuditFilterInput(To: "2026-13-01")))));
        Assert.Equal(["to"], Fields(SearchValidator.Validate(Search(new AuditFilterInput("2026-02-01", "2026-01-01")))));
        Assert.Equal(["to"], Fields(SearchValidator.Validate(Search(new AuditFilterInput("2025-01-01", "2026-01-03")))));
    }

    [Fact]
    public void Search_RefusesBadFiltersCursorsAndLimits()
    {
        var result = SearchValidator.Validate(Search(new AuditFilterInput(Actor: new string('a', 121), Action: new string('b', 51), ResourceType: new string('c', 121), CompanyId: "nope", Channel: "fax", Category: "other", Ip: "999.1.1.1"), new string('x', 101), "abc"));

        Assert.Equal(["action", "actor", "category", "channel", "company_id", "cursor", "ip", "limit", "resource_type"], Fields(result));
        Assert.Equal(["limit"], Fields(SearchValidator.Validate(Search(limit: "0"))));
        Assert.Equal(["limit"], Fields(SearchValidator.Validate(Search(limit: "201"))));
        Assert.Equal(["limit"], Fields(SearchValidator.Validate(Search(limit: "-3"))));
    }

    [Fact]
    public void Export_NeedsTheWindowAndShortKeys()
    {
        Assert.True(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput("2026-01-01", "2026-12-31"), null)).IsValid);
        Assert.True(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput("2026-01-01", "2026-01-01"), new string('k', 120))).IsValid);
        Assert.Equal(["from", "to"], Fields(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput(), null))));
        Assert.Equal(["idempotency_key"], Fields(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput("2026-01-01", "2026-01-02"), new string('k', 121)))));
        Assert.Equal(["to"], Fields(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput("2025-01-01", "2026-06-01"), null))));
        Assert.Equal(["to"], Fields(ExportValidator.Validate(new CreateAuditExportCommand(new AuditFilterInput("2026-03-01", "2026-02-01"), null))));
    }

    [Fact]
    public void Archive_ChecksTheRestoreTheCursorTheLimitAndTheFlag()
    {
        Assert.True(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, null, null)).IsValid);
        Assert.True(ArchiveValidator.Validate(new ListAuditArchiveQuery(Guid.NewGuid().ToString(), "123456789012", "500", "TRUE")).IsValid);
        Assert.True(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, "1", "0")).IsValid);
        Assert.Equal(["restore_id"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery("nope", null, null, null))));
        Assert.Equal(["cursor"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, "12a", null, null))));
        Assert.Equal(["cursor"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, "1234567890123", null, null))));
        Assert.Equal(["limit"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, "501", null))));
        Assert.Equal(["limit"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, "0", null))));
        Assert.Equal(["limit"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, "x", null))));
        Assert.Equal(["verify"], Fields(ArchiveValidator.Validate(new ListAuditArchiveQuery(null, null, null, "maybe"))));
    }

    [Fact]
    public void Package_EscapesCsvCellsAndNeutralizesFormulas()
    {
        var entries = new[]
        {
            Entry("=cmd|' /C calc'!A0", "plain"),
            Entry("with,comma", "say \"hi\""),
            Entry("-1+1", "line\nbreak"),
            Entry(string.Empty, "@SUM(1)"),
        };

        var csv = AuditPackageBuilder.ToCsv(entries);

        Assert.Contains("'=cmd|' /C calc'!A0", csv, StringComparison.Ordinal);
        Assert.Contains("\"with,comma\"", csv, StringComparison.Ordinal);
        Assert.Contains("say \"\"hi\"\"", csv, StringComparison.Ordinal);
        Assert.Contains("'-1+1", csv, StringComparison.Ordinal);
        Assert.Contains("'@SUM(1)", csv, StringComparison.Ordinal);
        Assert.StartsWith(string.Join(',', AuditPackageBuilder.CsvColumns), csv, StringComparison.Ordinal);
        Assert.Equal(14, AuditPackageBuilder.CsvColumns.Count);
        Assert.Throws<ArgumentNullException>(() => AuditPackageBuilder.ToCsv(null!));
        Assert.Throws<ArgumentNullException>(() => AuditPackageBuilder.Build(null!, []));
        Assert.Throws<ArgumentNullException>(() => AuditPackageBuilder.Build([], null!));
    }

    [Fact]
    public void Package_IsAZipWithThreeFilesAndIsReproducible()
    {
        var entries = new[] { Entry("one", "a"), Entry("two", "b") };

        var first = AuditPackageBuilder.Build(new JsonObject { ["export_id"] = "x" }, entries);
        var second = AuditPackageBuilder.Build(new JsonObject { ["export_id"] = "x" }, entries);

        using var zip = new ZipArchive(new MemoryStream(first), ZipArchiveMode.Read);
        Assert.Equal(["entries.csv", "entries.json", "manifest.json"], zip.Entries.Select(e => e.FullName));
        Assert.Equal(first, second);
        using var reader = new StreamReader(zip.GetEntry("manifest.json")!.Open(), Encoding.UTF8);
        Assert.Contains("\"files\"", reader.ReadToEnd(), StringComparison.Ordinal);
    }

    private static SearchAuditEntriesQuery Search(AuditFilterInput? filters = null, string? cursor = null, string? limit = null) =>
        new(filters ?? new AuditFilterInput(), cursor, limit);

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static AuditEntryDto Entry(string action, string resourceId) =>
        new(
            Guid.NewGuid(),
            1,
            "2026-12-09T10:00:00.000000Z",
            Guid.NewGuid(),
            Guid.NewGuid(),
            "crud",
            "M",
            action,
            "Invoice",
            resourceId,
            "user",
            null,
            "Ada",
            null,
            null,
            new JsonObject { ["old"] = new JsonObject(), ["new"] = new JsonObject() },
            new JsonObject { ["channel"] = "api", ["ip_address"] = "10.0.0.0" },
            "p",
            "h",
            1,
            2);
}
