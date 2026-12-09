// <copyright file="AdventureParksInspectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksInspectionTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ppe = AdventureParksTestSupport.Root + "/ppe";

    [Fact]
    public async Task AFailedInspectionSendsTheItemToMaintenance_AndOnlyAPassedAnnualOneUnlocksIt()
    {
        var world = await factory.SeedAdventureParksWorldAsync("InspectionFlow");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var today = AdventureParksTestSupport.Today();
        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("AD-1", ("next_inspection_due_date", today.AddDays(5).Iso())));
        var inspections = $"{Ppe}/{item.Id()}/inspections";

        using var failed = await op.PostAsJsonAsync(inspections, new { inspection_type = "DAILY_VISUAL", outcome = "FAIL", inspected_on = today.Iso(), notes = "Frayed" });
        var afterFail = (await (await op.GetAtAsync($"{Ppe}/{item.Id()}")).ReadJsonAsync()).GetProperty("data");
        using var dailyPass = await op.PostAsJsonAsync(inspections, new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = today.Iso() });
        var afterDaily = (await (await op.GetAtAsync($"{Ppe}/{item.Id()}")).ReadJsonAsync()).GetProperty("data");
        using var annual = await op.PostAsJsonAsync(inspections, new
        {
            inspection_type = "ANNUAL_EN365",
            outcome = "PASS",
            inspected_on = today.Iso(),
            inspector_name = "Bianchi",
            inspector_license_number = "CP-1",
            signature = "data:image/png;base64,AA",
            checklist = new object[] { new { key = "webbing_wear", ok = true }, new { key = "load_test", ok = false } },
        });
        var afterAnnual = (await (await op.GetAtAsync($"{Ppe}/{item.Id()}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, failed.StatusCode);
        Assert.Equal("MAINTENANCE_REQUIRED", afterFail.GetProperty("status").GetString());
        Assert.Equal(today.Iso(), afterFail.GetProperty("last_inspection_date").GetString());
        Assert.Equal(HttpStatusCode.Created, dailyPass.StatusCode);
        Assert.Equal("MAINTENANCE_REQUIRED", afterDaily.GetProperty("status").GetString());
        var log = (await annual.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(item.Id(), log.GetProperty("ppe_id").GetString());
        Assert.Equal("CP-1", log.GetProperty("inspector_license_number").GetString());
        Assert.Equal(today.AddMonths(12).Iso(), log.GetProperty("next_due_date").GetString());
        Assert.Equal(2, log.GetProperty("checklist").GetArrayLength());
        Assert.False(log.GetProperty("checklist")[1].GetProperty("ok").GetBoolean());
        Assert.Equal("AVAILABLE", afterAnnual.GetProperty("status").GetString());
        Assert.Equal(today.AddMonths(12).Iso(), afterAnnual.GetProperty("next_inspection_due_date").GetString());
    }

    [Fact]
    public async Task APassedInspectionNeverRevivesAnItemPastItsLifespan_AndAnExplicitDueDateIsKept()
    {
        var world = await factory.SeedAdventureParksWorldAsync("InspectionLife");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var today = AdventureParksTestSupport.Today();
        var old = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("OLD-1", ("manufacturer_max_lifespan_date", "2020-01-01")));
        var fine = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("FINE-1"));
        var due = today.AddDays(200).Iso();

        using var revive = await manager.PostAsJsonAsync($"{Ppe}/{old.Id()}/inspections", new { inspection_type = "ANNUAL_EN365", outcome = "PASS", inspected_on = today.Iso(), inspector_license_number = "CP-1" });
        using var explicitDue = await manager.PostAsJsonAsync($"{Ppe}/{fine.Id()}/inspections", new { inspection_type = "ANNUAL_EN365", outcome = "PASS", inspected_on = today.Iso(), inspector_license_number = "CP-1", next_due_date = due });
        using var incident = await manager.PostAsJsonAsync($"{Ppe}/{fine.Id()}/inspections", new { inspection_type = "INCIDENT", outcome = "FAIL", inspected_on = today.Iso(), next_due_date = due });

        var oldNow = (await (await manager.GetAtAsync($"{Ppe}/{old.Id()}")).ReadJsonAsync()).GetProperty("data");
        var fineNow = (await (await manager.GetAtAsync($"{Ppe}/{fine.Id()}")).ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, revive.StatusCode);
        Assert.Equal("EXPIRED_BLOCKED", oldNow.GetProperty("status").GetString());
        Assert.Equal(due, (await explicitDue.ReadJsonAsync()).GetProperty("data").GetProperty("next_due_date").GetString());
        Assert.Equal(due, (await incident.ReadJsonAsync()).GetProperty("data").GetProperty("next_due_date").GetString());
        Assert.Equal("MAINTENANCE_REQUIRED", fineNow.GetProperty("status").GetString());
        Assert.Equal(due, fineNow.GetProperty("next_inspection_due_date").GetString());
    }

    [Fact]
    public async Task AnOverdueAnnualInspectionBlocksTheItemUntilAPassedOneMovesTheDueDate()
    {
        var world = await factory.SeedAdventureParksWorldAsync("InspectionOverdue");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var today = AdventureParksTestSupport.Today();
        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("LATE-1", ("next_inspection_due_date", today.AddDays(-2).Iso())));

        var blocked = item;
        using var passed = await manager.PostAsJsonAsync($"{Ppe}/{item.Id()}/inspections", new { inspection_type = "ANNUAL_EN365", outcome = "PASS", inspected_on = today.Iso(), inspector_license_number = "CP-1" });
        var unlocked = (await (await manager.GetAtAsync($"{Ppe}/{item.Id()}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal("EXPIRED_BLOCKED", blocked.GetProperty("status").GetString());
        Assert.Equal("INSPECTION_OVERDUE", blocked.GetProperty("blocked_reason").GetString());
        Assert.Equal(HttpStatusCode.Created, passed.StatusCode);
        Assert.Equal("AVAILABLE", unlocked.GetProperty("status").GetString());
        Assert.True(unlocked.GetProperty("is_assignable").GetBoolean());
    }

    [Fact]
    public async Task Inspections_AreValidatedAndListedNewestFirst()
    {
        var world = await factory.SeedAdventureParksWorldAsync("InspectionList");
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("LIST-1"));
        var inspections = $"{Ppe}/{item.Id()}/inspections";

        using var noLicense = await op.PostAsJsonAsync(inspections, new { inspection_type = "ANNUAL_EN365", outcome = "PASS", inspected_on = "2026-06-15" });
        using var invalid = await op.PostAsJsonAsync(inspections, new
        {
            inspection_type = "X",
            outcome = "Y",
            inspected_on = "bad",
            signature = 5,
            next_due_date = "2020-01-01",
            checklist = new object[] { new { key = string.Empty, ok = (bool?)null }, 5 },
        });
        using var dueBefore = await op.PostAsJsonAsync(inspections, new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = "2026-06-15", next_due_date = "2026-06-01" });
        using var tooMany = await op.PostAsJsonAsync(inspections, new
        {
            inspection_type = "DAILY_VISUAL",
            outcome = "PASS",
            inspected_on = "2026-06-15",
            checklist = Enumerable.Range(0, 51).Select(index => new { key = "k" + index.ToString(CultureInfo.InvariantCulture), ok = true }).ToArray(),
        });
        using var empty = await op.PostAsJsonAsync(inspections, new { });
        foreach (var day in new[] { "2026-01-10", "2026-03-10", "2026-02-10" })
        {
            using var recorded = await op.PostAsJsonAsync(inspections, new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = day });
            Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        }

        var listed = await (await op.GetAtAsync(inspections)).ReadJsonAsync();
        using var unknownList = await op.GetAtAsync($"{Ppe}/{Guid.CreateVersion7()}/inspections");
        using var unknownPost = await op.PostAsJsonAsync($"{Ppe}/{Guid.CreateVersion7()}/inspections", new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = "2026-06-15" });
        using var foreignList = await foreign.GetAtAsync(inspections);
        using var foreignPost = await foreign.PostAsJsonAsync(inspections, new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = "2026-06-15" });

        Assert.True((await noLicense.ReadJsonAsync()).HasError("inspector_license_number"));
        var errors = await invalid.ReadJsonAsync();
        Assert.All(
            new[] { "inspection_type", "outcome", "inspected_on", "signature", "checklist.0.key", "checklist.0.ok", "checklist.1.key" },
            field => Assert.True(errors.HasError(field), field));
        Assert.True((await dueBefore.ReadJsonAsync()).HasError("next_due_date"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("checklist"));
        Assert.True((await empty.ReadJsonAsync()).HasError("inspection_type"));
        Assert.Equal(["2026-03-10", "2026-02-10", "2026-01-10"], listed.Strings("inspected_on"));
        Assert.Equal(HttpStatusCode.NotFound, unknownList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownPost.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPost.StatusCode);
    }

    [Fact]
    public async Task Alerts_ListTheLifespanAndInspectionDeadlinesAndTheDailyCheck()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeAlerts");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var today = AdventureParksTestSupport.Today();
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A1", ("manufacturer_max_lifespan_date", today.AddDays(10).Iso())));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A2", ("manufacturer_max_lifespan_date", today.AddDays(-1).Iso())));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A3", ("next_inspection_due_date", today.AddDays(5).Iso())));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A4", ("next_inspection_due_date", today.AddDays(-3).Iso())));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A5", ("manufacturer_max_lifespan_date", "2020-01-01"), ("status", "DECOMMISSIONED")));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A6", ("manufacturer_max_lifespan_date", today.AddDays(31).Iso())));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A7", ("manufacturer_max_lifespan_date", today.AddDays(30).Iso())));

        var before = (await (await owner.GetAtAsync(Ppe + "/alerts")).ReadJsonAsync()).GetProperty("data");
        using var check = await owner.PostAsJsonAsync(AdventureParksTestSupport.Root + "/courses/daily-opening-check", new
        {
            check_date = today.Iso(),
            checked_by_name = "Luca",
            signature = "data:image/png;base64,AA",
            items = new[] { new { key = "cables_tension", ok = true } },
        });
        var after = (await (await owner.GetAtAsync(Ppe + "/alerts")).ReadJsonAsync()).GetProperty("data");

        List<JsonElement> items = [.. before.GetProperty("items").EnumerateArray()];
        Assert.Equal(["A1", "A2", "A3", "A4", "A7"], [.. items.Select(i => i.GetProperty("serial_code").GetString()!)]);
        Assert.Equal(["LIFESPAN_EXPIRING", "LIFESPAN_EXPIRED", "INSPECTION_DUE_SOON", "INSPECTION_OVERDUE", "LIFESPAN_EXPIRING"], [.. items.Select(i => i.GetProperty("type").GetString()!)]);
        Assert.Equal([10, -1, 5, -3, 30], [.. items.Select(i => i.GetProperty("days").GetInt32())]);
        Assert.Equal(today.AddDays(10).Iso(), items[0].GetProperty("due_date").GetString());
        Assert.Equal("HELMET", items[0].GetProperty("category").GetString());
        var counts = before.GetProperty("counts");
        Assert.Equal(2, counts.GetProperty("lifespan_expiring").GetInt32());
        Assert.Equal(1, counts.GetProperty("lifespan_expired").GetInt32());
        Assert.Equal(1, counts.GetProperty("inspection_due_soon").GetInt32());
        Assert.Equal(1, counts.GetProperty("inspection_overdue").GetInt32());
        Assert.False(before.GetProperty("daily_check_done_today").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, check.StatusCode);
        Assert.True(after.GetProperty("daily_check_done_today").GetBoolean());
    }
}
