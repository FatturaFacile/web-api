// <copyright file="DataExportRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.DataExport;

namespace FatturaFacile.UnitTests.DataExport;

/// <summary>Periods, CSV, spreadsheets, validators and the states of an export.</summary>
public sealed class DataExportRulesTests
{
    /// <summary>One year fits, one day more does not.</summary>
    [Fact]
    public void Periods_AreComputed()
    {
        var today = new DateOnly(2026, 3, 15);

        Assert.True(DataExportDates.FitsOneYear(new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31)));
        Assert.False(DataExportDates.FitsOneYear(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)));
        Assert.Equal((new DateOnly(2026, 2, 1), new DateOnly(2026, 2, 28)), DataExportDates.RangeOf(DataExportPeriods.PreviousMonth, today));
        Assert.Equal((new DateOnly(2026, 1, 1), today), DataExportDates.RangeOf(DataExportPeriods.YearToDate, today));
        Assert.Equal((null, null), DataExportDates.RangeOf(DataExportPeriods.Everything, today));
        Assert.Equal(today.AddDays(1), DataExportDates.Next(DataExportFrequencies.Daily, today));
        Assert.Equal(today.AddDays(7), DataExportDates.Next(DataExportFrequencies.Weekly, today));
        Assert.Equal(today.AddMonths(1), DataExportDates.Next(DataExportFrequencies.Monthly, today));
        Assert.Null(DataExportDates.Parse("15.03.2026"));
    }

    /// <summary>Formulas are neutralised, numbers stay numbers.</summary>
    [Fact]
    public void Csv_NeutralisesTextOnly()
    {
        var text = Encoding.UTF8.GetString(DataExportCsv.Write(["a", "b", "c"], [["=1+1", -5.5m, null]]));

        Assert.Equal("\uFEFF\"a\";\"b\";\"c\"\r\n\"'=1+1\";\"-5.5\";\"\"\r\n", text);
    }

    /// <summary>Spreadsheets are read, suggested and refused when empty, too long or unreadable.</summary>
    [Fact]
    public void Spreadsheet_IsRead()
    {
        var sheet = SpreadsheetImport.Read("a.csv", Encoding.UTF8.GetBytes("Company Name,E-mail\nAlpha,a@x.example\n"));
        var long_ = "h\n" + string.Concat(Enumerable.Repeat("x\n", SpreadsheetImport.MaxRows + 1));

        Assert.Equal("Alpha", SpreadsheetImport.Values(sheet.Headers, sheet.Rows[0])["Company Name"]);
        Assert.Equal("E-mail", SpreadsheetImport.Suggest(sheet.Headers, SpreadsheetImport.ContactFields)["email"]);
        _ = Assert.Throws<RequestValidationException>(() => SpreadsheetImport.Read("a.csv", ReadOnlyMemory<byte>.Empty));
        _ = Assert.Throws<RequestValidationException>(() => SpreadsheetImport.Read("a.xlsx", new byte[] { 1, 2, 3 }));
        _ = Assert.Throws<RequestValidationException>(() => SpreadsheetImport.Read("a.csv", Encoding.UTF8.GetBytes(long_)));
        Assert.True(SpreadsheetImport.IsSupported("b.XLSX"));
        Assert.False(SpreadsheetImport.IsSupported("b.pdf"));
    }

    /// <summary>Requests are checked.</summary>
    [Fact]
    public void Validators_RefuseBadRequests()
    {
        var jobs = new CreateExportJobCommandValidator();
        var schedules = new SaveExportScheduleCommandValidator();

        Assert.True(jobs.Validate(new CreateExportJobCommand("invoices", null, null)).IsValid);
        Assert.False(jobs.Validate(new CreateExportJobCommand("invoices", "2026-02-01", "2026-01-01")).IsValid);
        Assert.False(jobs.Validate(new CreateExportJobCommand("accountant_archive", null, null)).IsValid);
        Assert.True(schedules.Validate(new SaveExportScheduleCommand(null, "accountant_archive", "monthly", "previous_month", null)).IsValid);
        Assert.False(schedules.Validate(new SaveExportScheduleCommand(null, "accountant_archive", "monthly", "all", null)).IsValid);
    }

    /// <summary>Only a completed, stored, unexpired export is downloadable.</summary>
    [Fact]
    public void Job_IsDownloadable()
    {
        var now = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        var job = new DataExportJob { Status = DataExportStatuses.Completed, StoragePath = "a/b.csv", ExpiresAt = now.AddDays(1) };

        Assert.True(job.IsDownloadable(now));
        Assert.False(job.IsDownloadable(now.AddDays(2)));
        job.Status = DataExportStatuses.Failed;
        Assert.False(job.IsDownloadable(now));
    }
}
