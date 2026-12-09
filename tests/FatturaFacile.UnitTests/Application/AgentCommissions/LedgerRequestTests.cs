// <copyright file="LedgerRequestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Enasarco;
using FatturaFacile.Application.AgentCommissions.Exports;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.AgentCommissions.Ledger;
using FatturaFacile.Application.Messaging;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class LedgerRequestTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", null)]
    [InlineData("   ", null)]
    [InlineData(" x ", "x")]
    public void Clean_TrimsAndTurnsBlankIntoNull(string? value, string? expected) => Assert.Equal(expected, QueryText.Clean(value));

    [Fact]
    public void Date_ReadsOnlyTheYearMonthDayForm()
    {
        Assert.Equal(new DateOnly(2026, 3, 9), QueryText.Date(" 2026-03-09 "));
        Assert.Null(QueryText.Date("09/03/2026"));
        Assert.Null(QueryText.Date("2026-3-9"));
        Assert.Null(QueryText.Date("junk"));
        Assert.Null(QueryText.Date(null));
    }

    [Fact]
    public void WholeNumber_AndUuid_AcceptOnlyTheirOwnForm()
    {
        var id = Guid.CreateVersion7();

        Assert.Equal(25, QueryText.WholeNumber(" 25 "));
        Assert.Equal(-3, QueryText.WholeNumber("-3"));
        Assert.Null(QueryText.WholeNumber("2.5"));
        Assert.Null(QueryText.WholeNumber("abc"));
        Assert.Null(QueryText.WholeNumber(null));
        Assert.Equal(id, QueryText.Uuid(id.ToString()));
        Assert.Null(QueryText.Uuid("x"));
        Assert.Null(QueryText.Uuid(" "));
    }

    [Fact]
    public void TheListOfTheLedger_IsValidated()
    {
        var validator = new ListLedgerQueryValidator();

        Assert.True(validator.Validate(new ListLedgerQuery(null, null, null, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListLedgerQuery(Guid.CreateVersion7().ToString(), "eligible", "collected", "2026-01-01", "2026-12-31", "INV", "200", "3")).IsValid);
        Assert.True(validator.Validate(new ListLedgerQuery(" ", " ", " ", " ", " ", " ", " ", " ")).IsValid);

        var errors = validator.Validate(new ListLedgerQuery("x", new string('s', 31), "y", "junk", "junk", new string('x', 61), "500", null)).Errors.Select(e => e.PropertyName).Order().ToList();

        Assert.Equal(["accrual_basis", "agent_profile_id", "from", "per_page", "search", "status", "to"], errors);
        Assert.Contains(validator.Validate(Query(perPage: "abc")).Errors, e => string.Equals(e.PropertyName, "per_page", StringComparison.Ordinal) && e.ErrorMessage.Contains("integer", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(Query(perPage: "0")).Errors, e => e.ErrorMessage.Contains("at least 1", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(Query(perPage: "201")).Errors, e => e.ErrorMessage.Contains("greater than 200", StringComparison.Ordinal));
        Assert.True(validator.Validate(Query(perPage: "1")).IsValid);
    }

    [Fact]
    public void ThePeriodOfASync_NeedsBothEndsInOrder()
    {
        var validator = new SyncCommissionsCommandValidator();
        var first = new Optional<DateOnly?>(new DateOnly(2026, 5, 1));
        var second = new Optional<DateOnly?>(new DateOnly(2026, 5, 31));

        Assert.True(validator.Validate(new SyncCommissionsCommand()).IsValid);
        Assert.True(validator.Validate(new SyncCommissionsCommand { From = first, To = second }).IsValid);
        Assert.True(validator.Validate(new SyncCommissionsCommand { From = first, To = first }).IsValid);
        Assert.Equal(["to"], validator.Validate(new SyncCommissionsCommand { From = first }).Errors.Select(e => e.PropertyName));
        Assert.Equal(["from"], validator.Validate(new SyncCommissionsCommand { To = second }).Errors.Select(e => e.PropertyName));
        Assert.Equal(["to"], validator.Validate(new SyncCommissionsCommand { From = second, To = first }).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void TheYearsOfTheOverviewAndTheExports_AreValidated()
    {
        var overview = new GetEnasarcoOverviewQueryValidator();
        var cu = new ExportCuQueryValidator();
        var enasarco = new ExportEnasarcoQueryValidator();

        Assert.True(overview.Validate(new GetEnasarcoOverviewQuery(null, null)).IsValid);
        Assert.True(overview.Validate(new GetEnasarcoOverviewQuery("2026", Guid.CreateVersion7().ToString())).IsValid);
        Assert.Equal(["agent_profile_id", "year"], overview.Validate(new GetEnasarcoOverviewQuery("1999", "x")).Errors.Select(e => e.PropertyName).Order());
        Assert.Equal(["year"], overview.Validate(new GetEnasarcoOverviewQuery("abc", null)).Errors.Select(e => e.PropertyName));
        Assert.True(cu.Validate(new ExportCuQuery("2026", null)).IsValid);
        Assert.Equal(["year"], cu.Validate(new ExportCuQuery(null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["year"], cu.Validate(new ExportCuQuery("2101", "it")).Errors.Select(e => e.PropertyName));
        Assert.True(enasarco.Validate(new ExportEnasarcoQuery("2026", null, null)).IsValid);
        Assert.True(enasarco.Validate(new ExportEnasarcoQuery("2026", "4", "de")).IsValid);
        Assert.Equal(["quarter", "year"], enasarco.Validate(new ExportEnasarcoQuery("1999", "5", null)).Errors.Select(e => e.PropertyName).Order());
        Assert.Equal(["quarter"], enasarco.Validate(new ExportEnasarcoQuery("2026", "0", null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["quarter"], enasarco.Validate(new ExportEnasarcoQuery("2026", "b", null)).Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void AFiscalParameter_IsValidated()
    {
        var validator = new SaveFiscalParameterCommandValidator();

        Assert.True(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("vat_rate"), MandateType = Opt.S("single"), Year = Opt.I(2026) }).IsValid);
        Assert.True(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("vat_rate"), Year = Opt.I(null) }).IsValid);
        Assert.Contains(validator.Validate(new SaveFiscalParameterCommand()).Errors, e => string.Equals(e.PropertyName, "code", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("nope") }).Errors, e => string.Equals(e.PropertyName, "code", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("vat_rate"), MandateType = Opt.S("x") }).Errors, e => string.Equals(e.PropertyName, "mandate_type", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("vat_rate"), Year = Opt.I(1999) }).Errors, e => string.Equals(e.PropertyName, "year", StringComparison.Ordinal));
        Assert.Contains(validator.Validate(new SaveFiscalParameterCommand { Code = Opt.S("vat_rate"), Year = Opt.I(2101) }).Errors, e => string.Equals(e.PropertyName, "year", StringComparison.Ordinal));
    }

    [Fact]
    public void TheCsvFile_StartsWithTheByteOrderMark_AndQuotesTheFieldsThatNeedIt()
    {
        var bytes = CsvDocument.ToBytes([["Year", "Name"], ["2026", "Anna Rossi"], ["2026", "a;b"], ["2026", "say \"hi\""], ["2026", "line\nbreak"], ["2026", "back\\slash"], [string.Empty, "plain"]]);

        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        Assert.Equal(
            "Year;Name\n2026;\"Anna Rossi\"\n2026;\"a;b\"\n2026;\"say \"\"hi\"\"\"\n2026;\"line\nbreak\"\n2026;\"back\\slash\"\n;plain\n",
            Encoding.UTF8.GetString(bytes[3..]));
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, CsvDocument.ToBytes([]));
        Assert.Throws<ArgumentNullException>(() => CsvDocument.ToBytes(null!));
    }

    [Fact]
    public void TheLanguageOfTheHeaders_IsTheRequestedOneOrItalian()
    {
        Assert.Null(ComplianceExportService.LocaleOf(null));
        Assert.Null(ComplianceExportService.LocaleOf("  "));
        Assert.NotNull(ComplianceExportService.LocaleOf("de"));
        Assert.NotNull(ComplianceExportService.LocaleOf("fr"));
        Assert.NotNull(ComplianceExportService.LocaleOf("en"));
        Assert.Equal(ComplianceExportService.LocaleOf("it"), ComplianceExportService.LocaleOf("xx"));
        Assert.Equal("text/csv; charset=UTF-8", AgentExportFile.CsvContentType);
    }

    [Fact]
    public void AnExportFile_KeepsItsParts()
    {
        var file = new AgentExportFile(new byte[] { 1, 2 }, AgentExportFile.CsvContentType, "cu-agents-2026.csv");

        Assert.Equal(2, file.Content.Length);
        Assert.Equal("cu-agents-2026.csv", file.FileName);
    }

    [Fact]
    public void TheCausalOfTheCu_IsQForASingleMandateAndRForAMultiMandate()
    {
        Assert.Equal("Q", ComplianceExportService.SingleMandateCausal);
        Assert.Equal("R", ComplianceExportService.MultiMandateCausal);
    }

    private static ListLedgerQuery Query(string? perPage) => new(null, null, null, null, null, null, perPage, null);
}
