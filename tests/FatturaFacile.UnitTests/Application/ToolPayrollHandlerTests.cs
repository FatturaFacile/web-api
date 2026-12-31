// <copyright file="ToolPayrollHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Tools;
using FatturaFacile.Application.Tools.EmployerCost;
using FatturaFacile.Application.Tools.NetSalary;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The handlers of the payroll tools: imported tariffs and printed estimates.</summary>
public sealed class ToolPayrollHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();

    /// <summary>A file in the record format of the federal tax administration is found and applied.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ImportedTariff_GivesTheTax()
    {
        // Synthetic records: a header, two progressive rows of code A0N and a deleted one.
        var file = string.Join(
            "\r\n",
            "00TI" + new string(' ', 60),
            Record("01", "A0N", 0, minimum: 0, rate: 500),
            Record("01", "A0N", 700000, minimum: 0, rate: 1000),
            Record("03", "A0N", 0, minimum: 0, rate: 9900));
        var reader = Reader([.. WithholdingTaxTariffParser.Parse(file).Select(r => Stored(r.Canton, r.TariffCode, DateOnly.FromDateTime(r.ValidFrom), r.IncomeFrom, r.RatePercent, Tenant))]);
        var handler = new CalculateNetSalaryQueryHandler(new StatutoryFrontierRulesProvider(), reader);

        var result = await handler.Handle(new CalculateNetSalaryQuery(new ToolNetSalaryCase { Situation = "source" }.ToInput()), CancellationToken.None);

        Assert.Equal(10m, result.Source!.RatePercent);
        Assert.Equal(8450m, result.Lines.Single(l => string.Equals(l.Code, "source", StringComparison.Ordinal)).Year);
    }

    /// <summary>Only the tariffs of the company, the canton and the year count; the newest file of the year wins.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tariffs_AreScopedToCompanyAndYear()
    {
        var january = new DateOnly(2026, 1, 1);
        var reader = Reader(
            Stored("TI", "A0N", january, 0m, 5m, Tenant),
            Stored("TI", "A0N", new DateOnly(2026, 7, 1), 0m, 6m, Tenant),
            Stored("TI", "A0N", new DateOnly(2025, 1, 1), 0m, 7m, Tenant),
            Stored("ZH", "A0Y", january, 0m, 8m, Tenant),
            Stored("GR", "A0N", january, 0m, 9m, Guid.NewGuid()));
        var calculate = new CalculateNetSalaryQueryHandler(new StatutoryFrontierRulesProvider(), reader);

        var list = await new ListNetSalaryTariffsQueryHandler(reader).Handle(new ListNetSalaryTariffsQuery(2026), CancellationToken.None);
        var ticino = await calculate.Handle(new CalculateNetSalaryQuery(new ToolNetSalaryCase { Situation = "source" }.ToInput()), CancellationToken.None);
        var missing = await calculate.Handle(new CalculateNetSalaryQuery(new ToolNetSalaryCase { Year = 2027, Situation = "source" }.ToInput()), CancellationToken.None);

        Assert.Equal([new NetSalaryTariffDto("TI", new DateOnly(2026, 7, 1)), new NetSalaryTariffDto("ZH", january)], list);
        Assert.Equal(6m, ticino.Source!.RatePercent);
        Assert.Null(missing.Source!.RatePercent);
        Assert.False((await new ListNetSalaryTariffsQueryValidator().ValidateAsync(new ListNetSalaryTariffsQuery(2020))).IsValid);
    }

    /// <summary>Both estimates print with their lines, notes and warnings.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Estimates_ArePrinted()
    {
        List<TabularPdfDocument> printed = [];
        var renderer = new Mock<ITabularPdfRenderer>();
        _ = renderer
            .Setup(r => r.RenderAsync(It.IsAny<TabularPdfDocument>(), 1, It.IsAny<CancellationToken>()))
            .Callback<TabularPdfDocument, int, CancellationToken>((document, _, _) => printed.Add(document))
            .ReturnsAsync([1, 2, 3]);
        var rules = new StatutoryFrontierRulesProvider();
        var net = new ExportNetSalaryQueryHandler(rules, Reader(), renderer.Object, Texts());
        var cost = new ExportEmployerCostQueryHandler(rules, renderer.Object, Texts());
        var cross = new ToolNetSalaryCase { Situation = "cross_new", Fx = 1m }.ToInput();

        var salary = await net.Handle(new ExportNetSalaryQuery(cross), CancellationToken.None);
        var employer = await cost.Handle(new ExportEmployerCostQuery(ToolEmployerCostCalculationTests.Input()), CancellationToken.None);

        Assert.Equal("net-salary-2026.pdf", salary.FileName);
        Assert.Equal("employer-cost-2026.pdf", employer.FileName);
        Assert.Equal(2, printed.Count(document => document.Rows.Count > 0));
        Assert.Contains(printed[0].Footer, line => line.Contains("TOOLS.NET_SALARY.IT_DUE", StringComparison.Ordinal));
        Assert.Contains(printed[0].Footer, line => line.Contains("R0N", StringComparison.Ordinal));
        Assert.Contains(printed[1].Rows, row => string.Equals(row[0], "TOOLS.EMPLOYER_COST.TOTAL", StringComparison.Ordinal));
    }

    private static string Record(string transaction, string code, int from, int minimum, int rate) => string.Create(
        CultureInfo.InvariantCulture,
        $"06{transaction}TI{code,-10}20260101{from:D9}000010000   {minimum:D9}{rate:D5}");

    private static PayrollWithholdingTaxTariffRecord Stored(string canton, string code, DateOnly validFrom, decimal from, decimal rate, Guid tenant)
    {
        var row = new PayrollWithholdingTaxTariffRecord
        {
            Canton = canton,
            TariffCode = code,
            ValidFrom = validFrom,
            IncomeFrom = from,
            RatePercent = rate,
        };
        row.AssignTenant(tenant);
        return row;
    }

    private static NetSalaryTariffReader Reader(params PayrollWithholdingTaxTariffRecord[] rows)
    {
        var tenant = new Mock<ITenantProvider>();
        _ = tenant.SetupGet(t => t.TenantId).Returns(Tenant);
        return new NetSalaryTariffReader(new InMemoryRepository<PayrollWithholdingTaxTariffRecord>(rows), tenant.Object);
    }

    private static ToolTexts Texts()
    {
        var translator = new Mock<ITranslator>();
        _ = translator
            .Setup(t => t.TranslateAsync(It.IsAny<string>(), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);
        return new ToolTexts(translator.Object);
    }
}
