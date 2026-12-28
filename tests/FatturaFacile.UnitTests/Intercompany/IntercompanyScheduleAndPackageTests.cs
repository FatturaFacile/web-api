// <copyright file="IntercompanyScheduleAndPackageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Intercompany;

/// <summary>Tests of the schedules, the statement validators, the package access and the package files.</summary>
public sealed class IntercompanyScheduleAndPackageTests
{
    private readonly IntercompanyRunFixtures _f = new();
    private readonly InMemoryRepository<IntercompanyConsolidationPackage> _packages = new();

    public IntercompanyScheduleAndPackageTests()
    {
        var parent = _f.Harness.Parent.Id;
        var subsidiary = _f.Harness.Subsidiary.Id;
        var members = JsonSerializer.Serialize(new object[]
        {
            new { tenant_id = parent, name = "Acme", ownership_percentage = "100.0000", consolidation_method = "full", is_parent = true, currency = "EUR", consolidation_basis = "own_year" },
            new { tenant_id = subsidiary, name = "Subsidiary", ownership_percentage = "80.0000", consolidation_method = "full", is_parent = false, currency = "EUR", consolidation_basis = "own_year" },
            new { tenant_id = _f.Harness.Outsider.Id, name = "Sub-subsidiary", ownership_percentage = "50.0000", consolidation_method = "proportional", is_parent = false, holder_tenant_id = subsidiary, currency = "EUR", consolidation_basis = "own_year" },
        });
        _f.Run.Snapshot(members, "[]", "[]", "[]", "{}", "{}");
    }

    [Fact]
    public void Shareholdings_MultiplyThroughTheHolders()
    {
        var schedule = IntercompanyRunSchedules.Shareholdings(_f.Run);

        Assert.Equal(["100.0000", "80.0000", "40.0000"], schedule.Rows.Select(r => r.EffectivePercentage));
        Assert.Equal(["100.0000", "100.0000", "50.0000"], schedule.Rows.Select(r => r.ConsolidationShare));
    }

    [Fact]
    public async Task Nci_ReadsTheMinorityLinesOfTheFullyConsolidatedEntities()
    {
        var sub = _f.Harness.Subsidiary.Id;
        _ = _f.Harness.AddRunBalance(_f.Run, _f.Harness.Subsidiary, "3000", "equity", -500m);
        var id = Guid.NewGuid();
        _f.Harness.RunLines.Items.Add(new ConsolidationAdjustmentLine(_f.Run.Id, id, 1, sub, "CONS-MINORITY", "Minority interest", "equity", 0m, 120m));
        _f.Harness.RunLines.Items.Add(new ConsolidationAdjustmentLine(_f.Run.Id, id, 2, sub, "CONS-MINORITY-PL", "Minority result", "expense", 20m, 0m));

        var schedule = await Schedules().NciAsync(_f.Run, _f.Group, default);

        var row = Assert.Single(schedule.Rows);
        Assert.Equal(("20.0000", "120.0000", "20.0000", "100.0000"), (row.NciPercentage, row.NciNetAssets, row.NciProfit, row.NciOpening));
        Assert.Equal(("500.0000", "120.0000", "20.0000"), (row.NetAssets, schedule.TotalNciNetAssets, schedule.TotalNciProfit));
    }

    [Fact]
    public async Task Figures_AddTheActiveManualAdjustmentsToTheEliminations()
    {
        _ = _f.Harness.AddRunBalance(_f.Run, _f.Harness.Parent, "4000", "revenue", -100m);
        _ = _f.Harness.AddRunAdjustment(_f.Run, 40m);
        _f.Manual.Items.Add(new IntercompanyManualAdjustment
        {
            RunId = _f.Run.Id,
            Lines = /*lang=json,strict*/ """[{"EntityTenantId":null,"AccountCode":"4000","AccountName":"Revenue","AccountType":"revenue","Debit":5,"Credit":0}]""",
        });
        _f.Manual.Items.Add(new IntercompanyManualAdjustment { RunId = _f.Run.Id, Status = "void" });

        var accounts = await Figures().AccountsAsync(_f.Run, default);

        var revenue = accounts.Single(a => string.Equals(a.Code, "4000", StringComparison.Ordinal));
        Assert.Equal((-100m, 45m, -55m), (revenue.Aggregated, revenue.Adjustments, revenue.Net));
    }

    [Theory]
    [InlineData(null, null, true)]
    [InlineData("oic17", "cash_flow", true)]
    [InlineData("usgaap", "all", false)]
    [InlineData("fer30", "notes", false)]
    public void StatementFilters_AreValidated(string? standard, string? statement, bool valid)
    {
        var id = Guid.NewGuid();

        var statements = new GetIntercompanyStatementsQueryValidator().Validate(new GetIntercompanyStatementsQuery(id) { Standard = standard, Statement = statement });
        var cashFlow = new GetIntercompanyCashFlowQueryValidator().Validate(new GetIntercompanyCashFlowQuery(id) { Standard = standard, Statement = statement });

        Assert.Equal((valid, valid), (statements.IsValid, cashFlow.IsValid));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("usgaap", false)]
    [InlineData("ifrs10", true)]
    public void PackageCommand_NeedsAKnownStandard(string? standard, bool valid) =>
        Assert.Equal(valid, new GenerateIntercompanyPackageCommandValidator().Validate(new GenerateIntercompanyPackageCommand(Guid.NewGuid()) { Standard = standard }).IsValid);

    [Fact]
    public async Task Package_ThatIsMissingIsNotFound()
    {
        var access = new IntercompanyPackageAccess(_packages, _f.Access);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => access.GetAsync(Guid.NewGuid(), default));

        Assert.Equal("not_found", error.Code);
    }

    [Fact]
    public void Renderer_WritesJsonCsvAndExcel_AndNeutralisesFormulas()
    {
        var package = new IntercompanyConsolidationPackage
        {
            Standard = "fer30",
            Payload = /*lang=json,strict*/ """{"meta":{},"balance_sheet":{"sections":[{"code":"assets","total":"-5.0000","total_standalone":"-5.0000","total_eliminations":"0.0000","lines":[{"account_code":"1000","account_name":"=SUM(A1)","standalone":"-5.0000","eliminations":"0.0000","consolidated":"-5.0000"}]}]},"income_statement":{"sections":[]},"cash_flow":{"lines":[{"code":"net_investment","section":"investing","amount":"1.0000"}],"operating":"0.0000"},"shareholdings":{"rows":[{"name":"Acme; S.p.A.","holder_tenant_id":null}]},"nci_schedule":{"rows":[]},"reciprocal_reconciliation":{"rows":[]},"elimination_ledger":{"entries":[{"elimination_type":"manual","description":"Fix","lines":[{"line_number":1,"account_code":"1000","debit":"1.0000"}]}]}}""",
        };

        var json = IntercompanyPackageRenderer.Render(package, format: null);
        var csv = IntercompanyPackageRenderer.Render(package, "csv");
        var xlsx = IntercompanyPackageRenderer.Render(package, "xlsx");

        var text = Encoding.UTF8.GetString(csv.Content.Span);
        Assert.Equal(package.Payload, Encoding.UTF8.GetString(json.Content.Span));
        Assert.Contains("#balance_sheet\n", text, StringComparison.Ordinal);
        Assert.Contains("assets;1000;'=SUM(A1);-5.0000;0.0000;-5.0000", text, StringComparison.Ordinal);
        Assert.Contains("\"Acme; S.p.A.\"", text, StringComparison.Ordinal);
        Assert.Contains("manual;Fix;;1;;1000;1.0000", text, StringComparison.Ordinal);
        Assert.EndsWith(".xlsx", xlsx.FileName, StringComparison.Ordinal);
        using var archive = new ZipArchive(new MemoryStream(xlsx.Content.ToArray()), ZipArchiveMode.Read);
        Assert.Equal(7, archive.Entries.Count(e => e.FullName.StartsWith("xl/worksheets/", StringComparison.Ordinal)));
    }

    private IntercompanyRunFigures Figures() => new(_f.Harness.RunStore, _f.Manual);

    private IntercompanyRunSchedules Schedules() => new(_f.Harness.RunStore, Figures());
}
