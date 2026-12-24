// <copyright file="IndustrialCostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The cost centers, drivers, driver matrix and BAB runs of the industrial cost accounting.</summary>
/// <param name="factory">The API host.</param>
public sealed class IndustrialCostingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/industrial-accounting";
    private const string Centers = Root + "/cost-centers";
    private const string Drivers = Root + "/drivers";
    private const string Matrix = Root + "/driver-matrix";
    private const string Runs = Root + "/allocation-runs";

    [Fact]
    public async Task CostCenters_AreCreatedListedChangedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialCenters");

        var parent = await scene.Client.CreateAsync(Centers, new { code = "P1", name = "Plant", category = "ProductionDirect", sub_category = "Production", allocation_order = 3, is_active = true });
        var child = await scene.Client.CreateAsync(Centers, new { code = "P2", name = "Line", category = "AuxiliaryService", parent_id = parent.Id(), allocation_order = 1 });
        using var invalid = await scene.Client.PostAsJsonAsync(Centers, new { });
        using var badFields = await scene.Client.PostAsJsonAsync(Centers, new { code = "x", name = "x", category = "other", sub_category = "none", allocation_order = -1, fixed_cost_pool = -1, kalkulatorische_interest_rate = 2 });
        using var badType = await scene.Client.PostAsJsonAsync(Centers, new { code = "x", name = "x", category = "ProductionDirect", fixed_cost_pool = "abc" });
        using var taken = await scene.Client.PostAsJsonAsync(Centers, new { code = "P1", name = "Again", category = "ProductionDirect" });
        using var orphan = await scene.Client.PostAsJsonAsync(Centers, new { code = "P3", name = "Orphan", category = "ProductionDirect", parent_id = Guid.NewGuid() });
        using var cycle = await scene.Client.PutAsJsonAsync($"{Centers}/{parent.Id()}", new { parent_id = child.Id() });
        using var updated = await scene.Client.PutAsJsonAsync($"{Centers}/{child.Id()}", new { name = "Line 2", standard_hourly_rate = 12.5m });
        using var forbidden = await scene.Reader.PostAsJsonAsync(Centers, new { code = "P9", name = "No", category = "ProductionDirect" });
        using var listed = await scene.Reader.GetAtAsync(Centers);
        using var hasChildren = await scene.Client.DeleteAtAsync($"{Centers}/{parent.Id()}");
        using var deleted = await scene.Client.DeleteAtAsync($"{Centers}/{child.Id()}");
        using var gone = await scene.Client.PutAsJsonAsync($"{Centers}/{child.Id()}", new { name = "Gone" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "category");
        (await badFields.ReadJsonAsync()).AssertErrors("category", "sub_category", "allocation_order", "fixed_cost_pool", "kalkulatorische_interest_rate");
        (await badType.ReadJsonAsync()).AssertErrors("fixed_cost_pool");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, orphan.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Line 2", changed.GetProperty("name").GetString());
        Assert.Equal(12.5m, changed.GetProperty("standard_hourly_rate").GetDecimal());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(["P2", "P1"], rows.EnumerateArray().Select(c => c.GetProperty("code").GetString()));
        Assert.Equal(HttpStatusCode.Conflict, hasChildren.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task DriversAndMatrix_AreSavedAndProtectSharedDefaults()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialDrivers");
        var shared = await factory.InGlobalScopeAsync(async context =>
        {
            var driver = new CostAllocationDriver { Code = "SQM", Name = "Area", UnitOfMeasure = "m2" };
            _ = context.Add(driver);
            _ = await context.SaveChangesAsync();
            return driver.Id;
        });
        var source = (await scene.Client.CreateAsync(Centers, new { code = "S", name = "Service", category = "AuxiliaryService" })).Id();
        var target = (await scene.Client.CreateAsync(Centers, new { code = "T", name = "Target", category = "ProductionDirect" })).Id();

        var own = await scene.Client.CreateAsync(Drivers, new { code = "KWH", name = "Energy", unit_of_measure = "kWh", source_module = "MANUAL", driver_type = "VARIABLE" });
        using var taken = await scene.Client.PostAsJsonAsync(Drivers, new { code = "KWH", name = "Energy", unit_of_measure = "kWh" });
        using var invalid = await scene.Client.PostAsJsonAsync(Drivers, new { source_module = "x", driver_type = "y" });
        using var updated = await scene.Client.PutAsJsonAsync($"{Drivers}/{own.Id()}", new { name = "Power" });
        using var readOnly = await scene.Client.PutAsJsonAsync($"{Drivers}/{shared}", new { name = "Mine" });
        using var missing = await scene.Client.PutAsJsonAsync($"{Drivers}/{Guid.NewGuid()}", new { name = "None" });
        using var listed = await scene.Reader.GetAtAsync(Drivers);

        using var saved = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = target, driver_id = shared, driver_quantity = 5 }));
        using var replaced = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = target, driver_id = shared, allocation_percentage = 40, is_override = false }));
        using var shown = await scene.Reader.GetAtAsync(Matrix + "?period_year=2026&period_month=1");
        using var current = await scene.Reader.GetAtAsync(Matrix);
        using var removed = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = target, driver_id = shared }));
        using var self = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = source, driver_quantity = 1 }));
        using var noCenter = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = Guid.NewGuid(), driver_quantity = 1 }));
        using var noDriver = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { source_cost_center_id = source, target_cost_center_id = target, driver_id = Guid.NewGuid(), driver_quantity = 1 }));
        using var empty = await scene.Client.PutAsJsonAsync(Matrix, new { });
        using var badCell = await scene.Client.PutAsJsonAsync(Matrix, Cells(new { allocation_percentage = 101 }));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "unit_of_measure", "source_module", "driver_type");
        Assert.Equal("Power", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.Conflict, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var drivers = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal([false, true], drivers.EnumerateArray().Where(d => string.Equals(d.GetProperty("code").GetString(), "KWH", StringComparison.Ordinal) || string.Equals(d.GetProperty("code").GetString(), "SQM", StringComparison.Ordinal)).Select(d => d.GetProperty("is_global").GetBoolean()));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var cell = Assert.Single((await replaced.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(40m, cell.GetProperty("allocation_percentage").GetDecimal());
        Assert.False(cell.GetProperty("is_override").GetBoolean());
        Assert.Equal(1, (await shown.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
        Assert.Equal(0, (await removed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCenter.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDriver.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("period_year", "period_month", "cells");
        (await badCell.ReadJsonAsync()).AssertErrors("cells.0.source_cost_center_id", "cells.0.target_cost_center_id", "cells.0.allocation_percentage");
    }

    [Fact]
    public async Task Runs_AreSimulatedClosedAndReported()
    {
        await using var scene = await Scene.OpenAsync(factory, "IndustrialRuns");
        var request = new { period_year = 2026, period_month = 1, accounting_standard = "CH_BAB_FER", allocation_method = "STEP_DOWN" };
        using var noProduction = await scene.Client.PostAsJsonAsync(Runs + "/simulate", request);
        var production = (await scene.Client.CreateAsync(Centers, new { code = "PROD", name = "Assembly", category = "ProductionDirect", allocation_order = 3, fixed_cost_pool = 1000, variable_cost_pool = 500, standard_hourly_rate = 10, capacity_normal_hours = 100, gl_account_prefix = "70" })).Id();
        var maintenance = (await scene.Client.CreateAsync(Centers, new { code = "MAINT", name = "Maintenance", category = "AuxiliaryService", allocation_order = 1, fixed_cost_pool = 300 })).Id();
        var admin = (await scene.Client.CreateAsync(Centers, new { code = "ADMIN", name = "Office", category = "StructureOverhead", allocation_order = 2, fixed_cost_pool = 200, kalkulatorische_depreciation_delta = 10, kalkulatorische_interest_rate = 0.12, invested_capital_base = 1000 })).Id();
        using var cells = await scene.Client.PutAsJsonAsync(Matrix, Cells(
            new { source_cost_center_id = maintenance, target_cost_center_id = production, allocation_percentage = 80 },
            new { source_cost_center_id = maintenance, target_cost_center_id = admin, allocation_percentage = 20 },
            new { source_cost_center_id = admin, target_cost_center_id = production, allocation_percentage = 100 }));
        await scene.BookAsync(factory, 700m);

        var hours = new[] { new { cost_center_id = production, actual_hours = 80, standard_hours_allowed = 70 } };
        var body = new { period_year = 2026, period_month = 1, accounting_standard = "CH_BAB_FER", allocation_method = "STEP_DOWN", hours };
        using var first = await scene.Client.PostAsJsonAsync(Runs + "/simulate", body);
        using var simulated = await scene.Client.PostAsJsonAsync(Runs + "/simulate", body);
        using var manual = await scene.Client.PostAsJsonAsync(Runs + "/simulate", new { period_year = 2026, period_month = 1, accounting_standard = "IT_OIC13", allocation_method = "RECIPROCAL_MATRIX", collect_from_erp = false });
        using var invalid = await scene.Client.PostAsJsonAsync(Runs + "/simulate", new { hours = new[] { new { actual_hours = -1 } } });
        using var closed = await scene.Client.PostAsJsonAsync(Runs + "/close", body);
        using var again = await scene.Client.PostAsJsonAsync(Runs + "/close", body);
        using var forbidden = await scene.Reader.PostAsJsonAsync(Runs + "/close", body);
        var run = (await closed.ReadJsonAsync()).GetProperty("data");
        var id = run.GetProperty("id").GetGuid();
        using var listed = await scene.Reader.GetAtAsync(Runs + "?period_year=2026&period_month=1");
        using var closedOnly = await scene.Reader.GetAtAsync(Runs + "?status=CLOSED");
        using var shown = await scene.Reader.GetAtAsync($"{Runs}/{id}");
        using var matrix = await scene.Reader.GetAtAsync($"{Runs}/{id}/matrix");
        using var journal = await scene.Reader.GetAtAsync($"{Runs}/{id}/journal");
        using var missing = await scene.Reader.GetAtAsync($"{Runs}/{Guid.NewGuid()}");
        using var missingMatrix = await scene.Reader.GetAtAsync($"{Runs}/{Guid.NewGuid()}/matrix");
        using var missingJournal = await scene.Reader.GetAtAsync($"{Runs}/{Guid.NewGuid()}/journal");
        using var inUse = await scene.Client.DeleteAtAsync($"{Centers}/{maintenance}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noProduction.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cells.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("SIMULATED", (await simulated.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var italian = (await manual.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, italian.GetProperty("kalkulatorische_adjustments").GetArrayLength());
        Assert.Equal(1500m, Result(italian, "PROD").GetProperty("primary_fixed_costs").GetDecimal() + Result(italian, "PROD").GetProperty("primary_variable_costs").GetDecimal());
        (await invalid.ReadJsonAsync()).AssertErrors("period_year", "period_month", "accounting_standard", "allocation_method", "hours.0.cost_center_id", "hours.0.actual_hours");
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var assembly = Result(run, "PROD");
        Assert.Equal(700m, assembly.GetProperty("primary_variable_costs").GetDecimal());
        Assert.Equal(2220m, assembly.GetProperty("total_allocated_cost").GetDecimal());
        Assert.Equal(27.75m, assembly.GetProperty("actual_hourly_rate").GetDecimal());
        Assert.Equal(1420m, assembly.GetProperty("price_variance").GetDecimal());
        Assert.Equal(100m, assembly.GetProperty("efficiency_variance").GetDecimal());
        Assert.Equal(200m, assembly.GetProperty("volume_absorption_variance").GetDecimal());
        Assert.Equal(20m, Result(run, "ADMIN").GetProperty("kalkulatorische_costs").GetDecimal());

        // The close replaced the Swiss simulation and left the Italian one of another method.
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await closedOnly.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(3, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("results").GetArrayLength());
        var sheet = (await matrix.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(["MAINT", "ADMIN", "PROD"], sheet.GetProperty("columns").EnumerateArray().Select(c => c.GetProperty("code").GetString()));
        Assert.Equal(11, sheet.GetProperty("rows").GetArrayLength());
        Assert.Equal(3, sheet.GetProperty("transfers").GetArrayLength());
        var postings = (await journal.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(run.GetProperty("analytical_journal_entries_count").GetInt32(), postings.GetArrayLength());
        Assert.Equal("2026-01-31", postings[0].GetProperty("date").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingMatrix.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingJournal.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
    }

    private static object Cells(params object[] rows) => new { period_year = 2026, period_month = 1, cells = rows };

    private static JsonElement Result(JsonElement run, string code) =>
        run.GetProperty("results").EnumerateArray().Single(r => string.Equals(r.GetProperty("cost_center").GetProperty("code").GetString(), code, StringComparison.Ordinal));

    private sealed class Scene : IAsyncDisposable
    {
        private Scene(PurchasesWorld world, HttpClient client, HttpClient reader)
        {
            World = world;
            Client = client;
            Reader = reader;
        }

        public PurchasesWorld World { get; }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            return new Scene(world, await factory.CreateBearerClientAsync(world.OwnerEmail), await factory.CreateBearerClientAsync(world.ReaderEmail));
        }

        public async Task BookAsync(ApiFactory factory, decimal amount)
        {
            var year = await Client.CreateFiscalYearAsync(2026);
            var period = Guid.Parse((await Client.CreateFiscalPeriodAsync(year.Id(), 2026, 1)).Id(), CultureInfo.InvariantCulture);
            var date = new DateOnly(2026, 1, 15);
            _ = await factory.InGlobalScopeAsync(async context =>
            {
                var expense = new LedgerAccount("7001", "Industrial costs", LedgerAccountTypes.Expense, NormalBalances.Debit);
                expense.AssignTenant(World.Tenant);
                var journal = new JournalEntry(period, "IC-1", date, date, "Costs", "statutory", "general");
                journal.AssignTenant(World.Tenant);
                journal.Post(DateTime.UtcNow, null);
                var line = new JournalLine(journal.Id, date, 1, expense.Id, "Costs", amount, 0m, "EUR", 1m, null, null);
                line.AssignTenant(World.Tenant);
                context.AddRange(expense, journal, line);
                return await context.SaveChangesAsync();
            });
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
