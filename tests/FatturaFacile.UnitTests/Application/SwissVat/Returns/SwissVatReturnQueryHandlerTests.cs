// <copyright file="SwissVatReturnQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.SwissVat.Returns;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SwissVat;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

/// <summary>
/// Covers the read side of the returns: list, show, flow, reconciliation, export history and download.
/// </summary>
public sealed class SwissVatReturnQueryHandlerTests
{
    private readonly SwissVatHarness _world = new();

    [Fact]
    public async Task List_FiltersByYearNewestPeriodFirst()
    {
        _ = await CalculateAsync(2025, 4);
        _ = await CalculateAsync(2026, 1);
        _ = await CalculateAsync(2026, 2);
        var handler = new ListSwissVatReturnsQueryHandler(_world.Returns);

        var all = await handler.Handle(new ListSwissVatReturnsQuery(), CancellationToken.None);
        var year = await handler.Handle(new ListSwissVatReturnsQuery(2025), CancellationToken.None);

        Assert.Equal(["2026-Q2", "2026-Q1", "2025-Q4"], all.Select(r => r.PeriodLabel));
        Assert.Equal(["2025-Q4"], year.Select(r => r.PeriodLabel));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsTheReturnOrNotFound()
    {
        var swissReturn = await CalculateAsync(2026, 1);
        var handler = new GetSwissVatReturnQueryHandler(_world.Returns);

        var dto = await handler.Handle(new GetSwissVatReturnQuery(swissReturn.Id), CancellationToken.None);

        Assert.Equal((swissReturn.Id, "0.00", "validated"), (dto.Id, dto.Box500PayableAmount, dto.Status));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSwissVatReturnQuery(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal(SwissVatRefusals.ReturnNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Flow_ReadsTheExportsOfTheReturn()
    {
        var swissReturn = await CalculateAsync(2026, 1);
        AddExport(swissReturn.Id, valid: true, day: 1);
        var handler = new GetSwissVatFlowQueryHandler(_world.Returns, _world.Exports);

        var flow = await handler.Handle(new GetSwissVatFlowQuery(swissReturn.Id), CancellationToken.None);

        Assert.Equal(("finalize", "finalize", "050", "2026-Q1"), (flow.CurrentStep, flow.NextAction, flow.Form, flow.PeriodLabel));
        Assert.True(flow.Steps.Single(s => string.Equals(s.Step, "export", StringComparison.Ordinal)).Completed);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSwissVatFlowQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Reconciliation_ReturnsTheScheduleTheReportAndTheSources()
    {
        var swissReturn = await CalculateAsync(2026, 1);
        _world.Translator
            .Setup(t => t.TranslateAsync("swiss_vat.boxes.200", It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Total turnover");
        var handler = new GetSwissVatReconciliationQueryHandler(_world.Returns, _world.Translator.Object);

        var report = await handler.Handle(new GetSwissVatReconciliationQuery(swissReturn.Id), CancellationToken.None);

        Assert.Equal((swissReturn.Id, "2026-Q1", "effective", true), (report.ReturnId, report.PeriodLabel, report.AccountingMethod, report.QuadraturaPassed));
        Assert.Equal(("200", "Total turnover", "swiss_vat.boxes.200"), (report.BoxSchedule[0].Code, report.BoxSchedule[0].Label, report.BoxSchedule[0].LabelKey));
        Assert.Equal("swiss_vat.boxes.205", report.BoxSchedule[1].Label);
        var rate = report.BoxSchedule.Single(b => string.Equals(b.Code, "303", StringComparison.Ordinal));
        Assert.Equal(("0.00", "8.10", "0.00", "302"), (rate.BaseAmount, rate.RatePercent, rate.TaxAmount, rate.EpochBoxAlias));
        Assert.Equal(4, report.ReconciliationLines.GetArrayLength());
        Assert.Equal(9, report.QuadraturaReport.GetProperty("checks").GetArrayLength());
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetSwissVatReconciliationQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Exports_AreListedNewestFirstForAnExistingReturn()
    {
        var swissReturn = await CalculateAsync(2026, 1);
        AddExport(swissReturn.Id, valid: false, day: 1);
        AddExport(swissReturn.Id, valid: true, day: 2);
        AddExport(Guid.NewGuid(), valid: true, day: 3);
        var handler = new ListSwissVatExportsQueryHandler(_world.Returns, _world.Exports);

        var exports = await handler.Handle(new ListSwissVatExportsQuery(swissReturn.Id), CancellationToken.None);

        Assert.Equal([true, false], exports.Select(e => e.XsdValid));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListSwissVatExportsQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Download_ReturnsTheStoredFile()
    {
        var export = AddExport(Guid.NewGuid(), valid: true, day: 1);
        var handler = new DownloadSwissVatExportQueryHandler(_world.Exports);

        var file = await handler.Handle(new DownloadSwissVatExportQuery(export.Id), CancellationToken.None);

        Assert.Equal(("application/xml", "file.xml", "<x/>"), (file.ContentType, file.FileName, Encoding.UTF8.GetString(file.Content.ToArray())));
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DownloadSwissVatExportQuery(Guid.NewGuid()), CancellationToken.None));
        Assert.Equal(SwissVatRefusals.ExportNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private Task<SwissVatReturn> CalculateAsync(int year, int number) =>
        _world.CalculateAsync(new CalculateSwissVatPeriodCommand { FiscalYear = year, PeriodNumber = number });

    private SwissVatXmlExport AddExport(Guid returnId, bool valid, int day)
    {
        var export = new SwissVatXmlExport(returnId, "effective", "2026-Q1", "file.xml", "<x/>", new string('a', 64), new DateTime(2026, 4, day, 0, 0, 0, DateTimeKind.Utc));
        export.RecordValidation(valid, valid, "[]");
        _world.Exports.Items.Add(export);
        return export;
    }
}
