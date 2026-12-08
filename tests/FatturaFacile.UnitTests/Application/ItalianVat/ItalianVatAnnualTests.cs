// <copyright file="ItalianVatAnnualTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Xml.Linq;
using FatturaFacile.Application.ItalianVat.Annual;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ItalianVatDeclarationHarness;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatAnnualTests
{
    private readonly ItalianVatDeclarationHarness _harness = new();

    [Fact]
    public async Task Calculate_ReconcilesTwelvePostedMonths()
    {
        AddYear();

        var result = await Calculate();

        Assert.Equal(("draft", true, "2640.00", "1320.00", "1320.00"), (result.Status, result.IsReconciled, result.TotalOutputVat, result.TotalInputVat, result.AnnualDebit));
        Assert.Equal(("0.00", "1320.00", "0.00", "0.00", 100), (result.AnnualCredit, result.LedgerBalance, result.Difference, result.PaidTotal, result.ProRataPercentage));
        Assert.Equal(12, result.Periods.Count);
        Assert.Empty(result.Diagnostics);
        _ = Assert.Single(_harness.Reconciliations.Added);
    }

    [Fact]
    public async Task Calculate_AccountsForPaymentsInterestAndThePriorCredit()
    {
        var first = _harness.AddPosted(1, Figures() with { PriorCreditUsed = 30m, InterestAmount = 1m, PayableAmount = 81m }, periodType: "quarterly");
        first.MarkPaid(new DateOnly(2025, 5, 16), Now, null, null);
        for (var quarter = 2; quarter <= 4; quarter++)
        {
            _ = _harness.AddPosted(quarter, periodType: "quarterly");
        }

        _ = _harness.AddJournal(new DateOnly(2025, 5, 16), debit: 81m);
        _ = _harness.AddJournal(new DateOnly(2025, 6, 1), credit: 500m, posted: false);
        _ = _harness.AddJournal(new DateOnly(2026, 1, 1), credit: 500m);

        var result = await Calculate();

        Assert.True(result.IsReconciled);
        Assert.Equal(("30.00", "1.00", "81.00", "330.00"), (result.PriorYearCredit, result.InterestTotal, result.PaidTotal, result.LedgerBalance));

        // 880 due - 440 deducted - 30 of prior credit - 80 paid without interest.
        Assert.Equal(("330.00", "0.00"), (result.AnnualDebit, result.AnnualCredit));
        Assert.Equal([true, false, false, false], result.Periods.Select(p => p.IsPaid));
    }

    [Fact]
    public async Task Calculate_ReportsACreditYear()
    {
        _ = _harness.AddPosted(1, Figures() with { OutputVat = 10m, PayableAmount = 0m }, booked: 0m);

        var result = await Calculate();

        Assert.Equal(("0.00", "100.00"), (result.AnnualDebit, result.AnnualCredit));
    }

    [Fact]
    public async Task Calculate_DiagnosesWhatKeepsTheYearOpen()
    {
        _ = _harness.AddPosted(1, booked: 100m);
        _harness.Settlements.Items.Add(Calculated(2));
        _harness.AddEntry(22m, 11m);

        var result = await Calculate();

        Assert.False(result.IsReconciled);
        Assert.Equal(["settlements_not_posted", "periods_missing", "pro_rata_not_definitive", "ledger_difference"], result.Diagnostics.Select(d => d.Code));
        Assert.Equal("1", Parameter(result, 0, "count"));
        Assert.Equal("2,3,4,5,6,7,8,9,10,11,12", Parameter(result, 1, "periods"));
        Assert.Equal("2025", Parameter(result, 2, "year"));
        Assert.Equal("10.00", Parameter(result, 3, "difference"));
        Assert.Equal("10.00", result.Difference);
    }

    [Fact]
    public async Task Calculate_WithoutSettlementsOrAccount_ReportsTheWholeYearMissing()
    {
        _harness.Accounts.Items.Clear();

        var result = await Calculate();

        Assert.Equal("1-12", Parameter(result, 0, "periods"));
        Assert.Equal(("0.00", "0.00", false), (result.LedgerBalance, result.PriorYearCredit, result.IsReconciled));
    }

    [Fact]
    public async Task Calculate_AdjustsTheDeductionWithTheDefinitiveProRata()
    {
        AddYear();
        _harness.AddEntry(22m, 11m);
        _harness.AddEntry(10m, 5m);
        _harness.AddEntry(99m, 1m, reason: "other");
        _harness.AddEntry(99m, 1m, type: "sales");
        var rate = new ItalianVatProRataRate(2025);
        rate.Record(1m, 2m, 60, definitive: false);
        rate.Record(3m, 4m, 75, definitive: true);
        _harness.Rates.Items.Add(rate);

        var result = await Calculate();

        // Allowed 16.50 + 7.50 against 11 + 5 deducted.
        Assert.Equal((75, "8.00", "1312.00", true), (result.ProRataPercentage, result.ProRataAdjustment, result.AnnualDebit, result.IsReconciled));
    }

    [Fact]
    public async Task Calculate_UpdatesTheDraftAndRefusesAFinalizedYear()
    {
        AddYear();
        var first = await Calculate();
        var second = await Calculate();
        var finalized = await Finalize();

        var locked = await Assert.ThrowsAsync<ConflictException>(Calculate);

        Assert.Equal(first.Id, second.Id);
        Assert.Equal(("finalized", "2026-04-10T08:00:00+00:00"), (finalized.Status, finalized.FinalizedAt));
        Assert.Equal(_harness.UserId, _harness.Reconciliations.Items.Single().FinalizedBy);
        Assert.Equal("italian_vat_annual_already_finalized", locked.Code);
    }

    [Fact]
    public async Task Finalize_RefusesAnUnreconciledYearAfterSavingTheCalculation()
    {
        var refusal = await Assert.ThrowsAsync<BusinessRuleViolationException>(Finalize);

        Assert.Equal(("italian_vat_annual_not_reconciled", "0.00"), (refusal.Code, refusal.Parameters!["difference"]));
        Assert.Equal("draft", _harness.Reconciliations.Items.Single().Status);
    }

    [Fact]
    public async Task Get_ReturnsTheCalculatedYearOr404()
    {
        var handler = new GetItalianVatAnnualQueryHandler(_harness.Annual);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetItalianVatAnnualQuery(2025), CancellationToken.None));
        var calculated = await Calculate();

        var found = await handler.Handle(new GetItalianVatAnnualQuery(2025), CancellationToken.None);

        Assert.Equal(("italian_vat_annual_not_found", calculated.Id), (missing.Code, found.Id));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Export_SummarisesTheRegistersByRateAndNature()
    {
        AddYear();
        _harness.AddEntry(22m, 11m);
        _harness.AddEntry(22m, 22m);
        _harness.AddEntry(0m, 0m, type: "sales", reason: null, rate: 0m, nature: "N4");
        _harness.AddEntry(10m, 10m, type: "receipts", reason: null, rate: 10m);
        AddRate();
        _ = await Calculate();

        var summary = (await Export("json")).Summary!;

        Assert.Equal(("Rossi Srl", "IT12345678903", string.Empty), (summary.Taxpayer.Name, summary.Taxpayer.VatNumber, summary.Taxpayer.FiscalCode));
        Assert.Equal(new ItalianVatSummaryRow("22.00", null, "176.00", "44.00", "33.00"), Assert.Single(summary.Registers.Purchases.Rows));
        Assert.Equal("N4", Assert.Single(summary.Registers.Sales.Rows).Nature);
        Assert.Equal(new ItalianVatSummaryTotals("40.00", "10.00", "10.00"), summary.Registers.Receipts.Totals);
        Assert.Equal((12, "100"), (summary.Settlements.Count, summary.Result.ProRataPercentage));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("xml")]
    public async Task Export_WritesTheXmlByDefault(string? format)
    {
        var settlement = _harness.AddPosted(1);
        settlement.MarkPaid(new DateOnly(2025, 2, 16), Now, null, null);
        _harness.AddEntry(0m, 0m, type: "sales", reason: null, rate: 0m, nature: "N4");
        _ = await Calculate();

        var export = await Export(format);

        Assert.Null(export.Summary);
        Assert.Equal(("riepilogo-iva-annuale-2025.xml", "application/xml; charset=UTF-8"), (export.File!.FileName, export.File.ContentType));
        var text = Encoding.UTF8.GetString(export.File.Content.Span);
        var root = XDocument.Parse(text).Root!;
        Assert.Equal(("RiepilogoDichiarazioneIvaAnnuale", "2025", "false"), (root.Name.LocalName, root.Attribute("anno")!.Value, root.Element("Riconciliata")!.Value));
        Assert.Equal("N4", root.Element("RegistroVendite")!.Element("Riepilogo")!.Element("Natura")!.Value);
        Assert.Equal("1", root.Element("LiquidazioniPeriodiche")!.Element("Periodo")!.Element("Ispaid")!.Value);
        Assert.Equal("110.00", root.Element("Risultato")!.Element("VersamentiEffettuati")!.Value);
    }

    [Fact]
    public async Task Export_RendersThePdf()
    {
        _ = await Calculate();
        var renderer = new Mock<IItalianVatAnnualSummaryRenderer>();
        _ = renderer.Setup(r => r.RenderAsync(It.IsAny<ItalianVatAnnualSummary>(), It.IsAny<CancellationToken>())).ReturnsAsync([1, 2]);

        var export = await new ExportItalianVatAnnualQueryHandler(_harness.SummaryBuilder, renderer.Object)
            .Handle(new ExportItalianVatAnnualQuery(2025, "pdf"), CancellationToken.None);

        Assert.Equal(("riepilogo-iva-annuale-2025.pdf", "application/pdf", 2), (export.File!.FileName, export.File.ContentType, export.File.Content.Length));
    }

    [Fact]
    public async Task Summary_FallsBackToTheNameAndAnUnknownCompany()
    {
        _ = await Calculate();
        _harness.Tenant.Rename("Rossi", "Rossi");
        var named = await _harness.SummaryBuilder.BuildAsync(2025, CancellationToken.None);
        _harness.TenantProvider.SetupGet(p => p.TenantId).Returns((Guid?)null);

        var anonymous = await _harness.SummaryBuilder.BuildAsync(2025, CancellationToken.None);

        Assert.Equal(("Rossi", string.Empty), (named.Taxpayer.Name, anonymous.Taxpayer.Name));
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("xml", true)]
    [InlineData("pdf", true)]
    [InlineData("json", true)]
    [InlineData("csv", false)]
    public void ExportValidator_ChecksTheFormat(string? format, bool valid) =>
        Assert.Equal(valid, new ExportItalianVatAnnualQueryValidator().Validate(new ExportItalianVatAnnualQuery(2025, format)).IsValid);

    private static string Parameter(ItalianVatAnnualDto result, int index, string name) =>
        Convert.ToString(result.Diagnostics[index].Params[name], CultureInfo.InvariantCulture)!;

    private void AddYear()
    {
        for (var month = 1; month <= 12; month++)
        {
            _ = _harness.AddPosted(month);
        }
    }

    private void AddRate()
    {
        var rate = new ItalianVatProRataRate(2024);
        _harness.Rates.Items.Add(rate);
    }

    private Task<ItalianVatAnnualDto> Calculate() =>
        new CalculateItalianVatAnnualCommandHandler(_harness.Annual).Handle(new CalculateItalianVatAnnualCommand(2025), CancellationToken.None);

    private Task<ItalianVatAnnualDto> Finalize() =>
        new FinalizeItalianVatAnnualCommandHandler(_harness.Annual, _harness.Reconciliations, _harness.User.Object, _harness.Clock.Object, _harness.UnitOfWork.Object)
            .Handle(new FinalizeItalianVatAnnualCommand(2025), CancellationToken.None);

    private Task<ItalianVatAnnualExport> Export(string? format) =>
        new ExportItalianVatAnnualQueryHandler(_harness.SummaryBuilder, Mock.Of<IItalianVatAnnualSummaryRenderer>())
            .Handle(new ExportItalianVatAnnualQuery(2025, format), CancellationToken.None);
}
