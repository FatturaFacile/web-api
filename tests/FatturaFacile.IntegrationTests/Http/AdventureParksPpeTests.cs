// <copyright file="AdventureParksPpeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksPpeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ppe = AdventureParksTestSupport.Root + "/ppe";

    [Fact]
    public async Task Create_RegistersTheItemWithItsLifeFigures()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeCreate");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var today = AdventureParksTestSupport.Today();

        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody(
            "HEL-1",
            ("size", "UNIVERSAL"),
            ("brand", "Petzl"),
            ("purchase_date", today.AddDays(-10).Iso()),
            ("manufacturer_max_lifespan_date", today.AddDays(90).Iso()),
            ("next_inspection_due_date", today.AddDays(60).Iso()),
            ("min_height_cm", 100),
            ("max_height_cm", 200),
            ("cumulative_usage_hours", 1.255)));

        Assert.Equal("HEL-1", item.GetProperty("serial_code").GetString());
        Assert.Equal("AVAILABLE", item.GetProperty("status").GetString());
        Assert.Equal("Petzl", item.GetProperty("brand").GetString());
        Assert.Equal(90, item.GetProperty("lifespan_remaining_days").GetInt32());
        Assert.Equal(10m, item.GetProperty("lifespan_percent_used").GetDecimal());
        Assert.True(item.GetProperty("is_assignable").GetBoolean());
        Assert.Equal(JsonValueKind.Null, item.GetProperty("blocked_reason").ValueKind);
        Assert.Equal(1.26m, item.GetProperty("cumulative_usage_hours").GetDecimal());
        Assert.Equal(0, item.GetProperty("rental_cycle_count").GetInt32());
    }

    [Fact]
    public async Task Create_BlocksAnItemWhoseLifeAlreadyRanOut()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeExpired");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var item = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("OLD-1", ("manufacturer_max_lifespan_date", "2020-01-01")));

        Assert.Equal("EXPIRED_BLOCKED", item.GetProperty("status").GetString());
        Assert.Equal("LIFESPAN_EXPIRED", item.GetProperty("blocked_reason").GetString());
        Assert.False(item.GetProperty("is_assignable").GetBoolean());
        Assert.True(item.GetProperty("lifespan_remaining_days").GetInt32() < 0);
    }

    [Fact]
    public async Task Create_RefusesInvalidDataAndDuplicateSerialCodes()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("DUP-1"));

        using var empty = await owner.PostAsJsonAsync(Ppe, new { });
        using var invalid = await owner.PostAsJsonAsync(Ppe, new
        {
            serial_code = "S",
            category = "NOPE",
            size = "HUGE",
            min_height_cm = 10,
            max_height_cm = "x",
            manufacturer_max_lifespan_date = "2030/01/01",
            status = "Z",
            rental_cycle_count = -1,
            cumulative_usage_hours = -1,
            notes = 5,
        });
        using var inverted = await owner.PostAsJsonAsync(Ppe, AdventureParksTestSupport.PpeBody("INV-1", ("min_weight_kg", 80), ("max_weight_kg", 70)));
        using var duplicate = await owner.PostAsJsonAsync(Ppe, AdventureParksTestSupport.PpeBody("DUP-1"));

        var emptyBody = await empty.ReadJsonAsync();
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.All(new[] { "serial_code", "category", "manufacturer_max_lifespan_date" }, field => Assert.True(emptyBody.HasError(field)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.All(
            new[] { "category", "size", "min_height_cm", "max_height_cm", "manufacturer_max_lifespan_date", "status", "rental_cycle_count", "cumulative_usage_hours", "notes" },
            field => Assert.True(invalidBody.HasError(field), field));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inverted.StatusCode);
        Assert.True((await inverted.ReadJsonAsync()).HasError("max_weight_kg"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("adventure_parks_serial_taken", await duplicate.ProblemCodeAsync());
    }

    [Fact]
    public async Task Batch_NumbersTheSerialCodesAfterTheHighestOneEverUsed()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeBatch");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var body = new { category = "HARNESS", size = "ADULT", prefix = "AD", count = 3, manufacturer_max_lifespan_date = "2099-12-31", brand = "Petzl", status = "IN_USE" };

        using var first = await manager.PostAsJsonAsync(Ppe + "/batch", body);
        using var second = await manager.PostAsJsonAsync(Ppe + "/batch", new { category = "HARNESS", prefix = "AD", count = 2, manufacturer_max_lifespan_date = "2099-12-31" });
        var firstBody = await first.ReadJsonAsync();
        var created = firstBody.GetProperty("data");
        var secondBody = await second.ReadJsonAsync();
        using var removed = await manager.DeleteAtAsync($"{Ppe}/{secondBody.GetProperty("data")[1].Id()}");
        using var third = await manager.PostAsJsonAsync(Ppe + "/batch", new { category = "HARNESS", prefix = "AD", count = 1, manufacturer_max_lifespan_date = "2099-12-31" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(["AD-000001", "AD-000002", "AD-000003"], firstBody.Serials());
        Assert.All(created.EnumerateArray(), row => Assert.Equal("ADULT", row.GetProperty("size").GetString()));
        Assert.All(created.EnumerateArray(), row => Assert.Equal("AVAILABLE", row.GetProperty("status").GetString()));
        Assert.Equal(["AD-000004", "AD-000005"], secondBody.Serials());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(["AD-000006"], (await third.ReadJsonAsync()).Serials());
    }

    [Fact]
    public async Task Batch_RefusesAnInvalidPrefixAndCount()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeBatchInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PostAsJsonAsync(Ppe + "/batch", new { category = "HARNESS", prefix = "-bad", count = 501, manufacturer_max_lifespan_date = "2099-12-31" });
        using var tooFew = await owner.PostAsJsonAsync(Ppe + "/batch", new { category = "HARNESS", prefix = "OK", count = 0, manufacturer_max_lifespan_date = "2099-12-31" });
        using var empty = await owner.PostAsJsonAsync(Ppe + "/batch", new { });

        var invalidBody = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(invalidBody.HasError("prefix"));
        Assert.True(invalidBody.HasError("count"));
        Assert.True((await tooFew.ReadJsonAsync()).HasError("count"));
        var emptyBody = await empty.ReadJsonAsync();
        Assert.All(new[] { "prefix", "count", "category", "manufacturer_max_lifespan_date" }, field => Assert.True(emptyBody.HasError(field)));
    }

    [Fact]
    public async Task List_FiltersSearchesAndOrdersBySerialCode()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeList");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("B-2", ("category", "HARNESS"), ("size", "ADULT"), ("brand", "Petzl")));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("A-1", ("category", "HARNESS"), ("size", "JUNIOR"), ("model", "Pro")));
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("C-3", ("batch_number", "LOT-9"), ("status", "MAINTENANCE_REQUIRED")));

        var all = await (await owner.GetAtAsync(Ppe)).ReadJsonAsync();
        var harnesses = await (await owner.GetAtAsync(Ppe + "?category=HARNESS")).ReadJsonAsync();
        var adults = await (await owner.GetAtAsync(Ppe + "?size=ADULT")).ReadJsonAsync();
        var maintenance = await (await owner.GetAtAsync(Ppe + "?status=MAINTENANCE_REQUIRED")).ReadJsonAsync();
        var byBrand = await (await owner.GetAtAsync(Ppe + "?search=PETZL")).ReadJsonAsync();
        var byModel = await (await owner.GetAtAsync(Ppe + "?search=pro")).ReadJsonAsync();
        var byBatch = await (await owner.GetAtAsync(Ppe + "?search=lot-9")).ReadJsonAsync();
        var bySerial = await (await owner.GetAtAsync(Ppe + "?search=a-1")).ReadJsonAsync();
        using var invalid = await owner.GetAtAsync(Ppe + "?category=NOPE&size=HUGE&status=Z&search=" + new string('a', 101));

        Assert.Equal(["A-1", "B-2", "C-3"], all.Serials());
        Assert.Equal(["A-1", "B-2"], harnesses.Serials());
        Assert.Equal(["B-2"], adults.Serials());
        Assert.Equal(["C-3"], maintenance.Serials());
        Assert.Equal(["B-2"], byBrand.Serials());
        Assert.Equal(["A-1"], byModel.Serials());
        Assert.Equal(["C-3"], byBatch.Serials());
        Assert.Equal(["A-1"], bySerial.Serials());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.All(new[] { "category", "size", "status", "search" }, field => Assert.True(errors.HasError(field), field));
    }

    [Fact]
    public async Task Show_Update_AndDelete_WorkOnTheItemsOfTheTenantOnly()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeCrud");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("HEL-1", ("brand", "Petzl"), ("min_height_cm", 100), ("max_height_cm", 200)));
        var path = $"{Ppe}/{item.Id()}";
        var missing = $"{Ppe}/{Guid.CreateVersion7()}";

        using var shown = await manager.GetAtAsync(path);
        using var foreignShow = await foreign.GetAtAsync(path);
        using var unknownShow = await manager.GetAtAsync(missing);
        using var updated = await manager.PutAsJsonAsync(path, new { brand = "Black Diamond", min_height_cm = (int?)null, size = (string?)null, notes = "checked" });
        using var foreignUpdate = await foreign.PutAsJsonAsync(path, new { brand = "x" });
        using var unknownUpdate = await manager.PutAsJsonAsync(missing, new { brand = "x" });
        using var foreignDelete = await foreign.DeleteAtAsync(path);

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("HEL-1", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("serial_code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal("adventure_parks_ppe_not_found", await foreignShow.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Black Diamond", changed.GetProperty("brand").GetString());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("min_height_cm").ValueKind);
        Assert.Equal(200, changed.GetProperty("max_height_cm").GetInt32());
        Assert.Equal("UNIVERSAL", changed.GetProperty("size").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);

        using var deleted = await manager.DeleteAtAsync(path);
        using var gone = await manager.GetAtAsync(path);
        using var again = await manager.DeleteAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Update_ChecksTheSerialCodeTheRangesAndBlocksAnExpiredItem()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeUpdate");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        _ = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("TAKEN-1"));
        var item = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("MINE-1", ("min_weight_kg", 50)));
        var path = $"{Ppe}/{item.Id()}";

        using var duplicate = await manager.PutAsJsonAsync(path, new { serial_code = "TAKEN-1" });
        using var same = await manager.PutAsJsonAsync(path, new { serial_code = "MINE-1" });
        using var renamed = await manager.PutAsJsonAsync(path, new { serial_code = "MINE-2" });
        using var belowStored = await manager.PutAsJsonAsync(path, new { max_weight_kg = 40 });
        using var emptied = await manager.PutAsJsonAsync(path, new { serial_code = (string?)null, category = (string?)null, manufacturer_max_lifespan_date = (string?)null });
        using var expired = await manager.PutAsJsonAsync(path, new { manufacturer_max_lifespan_date = "2020-01-01" });

        Assert.Equal("adventure_parks_serial_taken", await duplicate.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal("MINE-2", (await renamed.ReadJsonAsync()).GetProperty("data").GetProperty("serial_code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, belowStored.StatusCode);
        Assert.Equal("adventure_parks_range_invalid", await belowStored.ProblemCodeAsync());
        var emptiedBody = await emptied.ReadJsonAsync();
        Assert.All(new[] { "serial_code", "category", "manufacturer_max_lifespan_date" }, field => Assert.True(emptiedBody.HasError(field), field));
        var blocked = (await expired.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("EXPIRED_BLOCKED", blocked.GetProperty("status").GetString());
        Assert.Equal("LIFESPAN_EXPIRED", blocked.GetProperty("blocked_reason").GetString());
    }

    [Fact]
    public async Task Delete_RefusesAnItemOutWithAVisitor_AndAllowsReusingTheSerialCodeOfADeletedOne()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeDelete");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var rented = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("OUT-1", ("status", "IN_USE")));
        var free = await manager.CreatePpeAsync(AdventureParksTestSupport.PpeBody("FREE-1"));

        using var refused = await manager.DeleteAtAsync($"{Ppe}/{rented.Id()}");
        using var deleted = await manager.DeleteAtAsync($"{Ppe}/{free.Id()}");
        using var recreated = await manager.PostAsJsonAsync(Ppe, AdventureParksTestSupport.PpeBody("FREE-1"));

        var refusal = await refused.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("ppe_in_use", refusal.GetProperty("code").GetString());
        Assert.Equal("OUT-1", refusal.GetProperty("context").GetProperty("serial_code").GetString());
        Assert.True(refusal.GetProperty("errors").TryGetProperty("ppe_in_use", out _));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task Items_AreInvisibleToOtherTenants()
    {
        var world = await factory.SeedAdventureParksWorldAsync("PpeIsolation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        _ = await owner.CreatePpeAsync(AdventureParksTestSupport.PpeBody("MINE-1"));
        _ = await foreign.CreatePpeAsync(AdventureParksTestSupport.PpeBody("MINE-1"));

        var own = await (await owner.GetAtAsync(Ppe)).ReadJsonAsync();
        var theirs = await (await foreign.GetAtAsync(Ppe)).ReadJsonAsync();

        Assert.Equal(["MINE-1"], own.Serials());
        Assert.Equal(["MINE-1"], theirs.Serials());
        Assert.NotEqual(own.GetProperty("data")[0].Id(), theirs.GetProperty("data")[0].Id());
    }
}
