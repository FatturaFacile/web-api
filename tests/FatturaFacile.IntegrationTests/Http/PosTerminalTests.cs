// <copyright file="PosTerminalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The tills, cashier shifts, cash drawer and counter endpoints of the point of sale over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PosTerminalTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/pos-terminal";
    private const string Terminals = Root + "/terminals";
    private const string Sessions = Root + "/sessions";

    /// <summary>Tills are validated, created, changed and deleted, and stay private to their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Terminals_AreManaged_AndTenantIsolated()
    {
        var world = await SeedAsync("PosTills");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        using var anonymous = factory.CreateClient();

        using var unauthenticated = await anonymous.GetAsync(new Uri(Terminals, UriKind.Relative));
        using var forbidden = await denied.GetAtAsync(Terminals);
        using var readOnly = await reader.PostAsJsonAsync(Terminals, new { terminal_code = "X", name = "X", warehouse_id = world.Warehouse });
        using var invalid = await client.PostAsJsonAsync(Terminals, new { jurisdiction = "DE" });
        using var badWarehouse = await client.PostAsJsonAsync(Terminals, new { terminal_code = "T0", name = "Zero", warehouse_id = Guid.NewGuid() });
        var terminal = await client.CreateAsync(Terminals, new
        {
            terminal_code = "T1",
            name = "Counter",
            warehouse_id = world.Warehouse,
            jurisdiction = "CH",
            settings = new { loyalty_point_value = 0.05, shortcuts = new { search = "F3" } },
        });
        var item = $"{Terminals}/{terminal.Id()}";
        using var duplicate = await client.PostAsJsonAsync(Terminals, new { terminal_code = "T1", name = "Copy", warehouse_id = world.Warehouse });
        using var updated = await client.PutAsJsonAsync(item, new { name = "Front counter", is_active = false });
        using var active = await reader.GetAtAsync(Terminals + "?active=1");
        using var shown = await reader.GetAtAsync(item);
        using var hidden = await foreign.GetAtAsync(item);
        using var hiddenList = await foreign.GetAtAsync(Terminals);
        using var foreignDelete = await foreign.DeleteAsync(new Uri(item, UriKind.Relative));
        using var deleted = await client.DeleteAsync(new Uri(item, UriKind.Relative));
        using var gone = await client.GetAtAsync(item);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWarehouse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var changed = await DataAsync(updated);
        Assert.Equal("Front counter", changed.GetProperty("name").GetString());
        Assert.Equal("chf_005", changed.GetProperty("settings").GetProperty("rounding").GetProperty("mode").GetString());
        Assert.Equal("0.0500", changed.GetProperty("settings").GetProperty("loyalty_point_value").GetString());
        Assert.Equal("F3", changed.GetProperty("settings").GetProperty("shortcuts").GetProperty("search").GetString());
        Assert.Equal(0, (await DataAsync(active)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, (await DataAsync(hiddenList)).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>One shift holds a till; the drawer is idempotent, never goes negative and is counted blind.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sessions_HoldTheTill_AndTheDrawerIsGuarded()
    {
        var world = await SeedAsync("PosShifts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        var terminal = await client.CreateAsync(Terminals, new { terminal_code = "T1", name = "Counter", warehouse_id = world.Warehouse });
        var key = Guid.NewGuid();

        using var invalid = await client.PostAsJsonAsync(Sessions, new { opening_cash_float = -1 });
        var session = await client.CreateAsync(Sessions, new { pos_terminal_id = terminal.Id(), opening_cash_float = 100, client_offline_uuid = key });
        var retried = await client.CreateAsync(Sessions, new { pos_terminal_id = terminal.Id(), opening_cash_float = 100, client_offline_uuid = key });
        using var second = await client.PostAsJsonAsync(Sessions, new { pos_terminal_id = terminal.Id(), opening_cash_float = 5 });
        using var held = await client.DeleteAsync(new Uri($"{Terminals}/{terminal.Id()}", UriKind.Relative));
        using var current = await client.GetAtAsync($"{Sessions}/current?pos_terminal_id={terminal.Id()}");
        using var none = await client.GetAtAsync($"{Sessions}/current?pos_terminal_id={Guid.NewGuid()}");

        var drawer = $"{Sessions}/{session.Id()}/cash-movements";
        var movement = Guid.NewGuid();
        using var badMovement = await client.PostAsJsonAsync(drawer, new { type = "gift", amount = 0 });
        using var recorded = await client.PostAsJsonAsync(drawer, new { client_offline_uuid = movement, type = "cash_in", amount = 20 });
        using var replayed = await client.PostAsJsonAsync(drawer, new { client_offline_uuid = movement, type = "cash_in", amount = 20 });
        using var tooMuch = await client.PostAsJsonAsync(drawer, new { client_offline_uuid = Guid.NewGuid(), type = "cash_out", amount = 121 });
        using var dropped = await client.PostAsJsonAsync(drawer, new { client_offline_uuid = Guid.NewGuid(), type = "safe_drop", amount = 120, reason = "safe" });
        using var movements = await client.GetAtAsync(drawer);
        using var listed = await client.GetAtAsync($"{Sessions}?pos_terminal_id={terminal.Id()}&status=open&per_page=1");
        using var closing = await client.PostAsJsonAsync($"{Sessions}/{session.Id()}/begin-closing", new { });
        using var closingAgain = await client.PostAsJsonAsync($"{Sessions}/{session.Id()}/begin-closing", new { });
        using var late = await client.PostAsJsonAsync(drawer, new { client_offline_uuid = Guid.NewGuid(), type = "cash_in", amount = 1 });
        using var shown = await client.GetAtAsync($"{Sessions}/{session.Id()}");
        using var hidden = await foreign.GetAtAsync($"{Sessions}/{session.Id()}");
        using var hiddenDrawer = await foreign.GetAtAsync(drawer);
        using var hiddenClosing = await foreign.PostAsJsonAsync($"{Sessions}/{session.Id()}/begin-closing", new { });
        using var foreignOpen = await foreign.PostAsJsonAsync(Sessions, new { pos_terminal_id = terminal.Id(), opening_cash_float = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(session.Id(), retried.Id());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, held.StatusCode);
        Assert.Equal(session.Id(), (await DataAsync(current)).Id());
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMovement.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recorded.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replayed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.Created, dropped.StatusCode);
        Assert.Equal(2, (await DataAsync(movements)).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal("closing_control", (await DataAsync(closing)).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, closingAgain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.False((await DataAsync(shown)).TryGetProperty("expected_closing_cash", out _));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenDrawer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenClosing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignOpen.StatusCode);
    }

    /// <summary>A walk-in customer is created once and appears with the products in the offline catalog of the till.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Counter_CreatesCustomersOnce_AndBuildsTheCatalog()
    {
        var world = await SeedAsync("PosCounter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignEmail);
        var terminal = await client.CreateAsync(Terminals, new { terminal_code = "T1", name = "Counter", warehouse_id = world.Warehouse });
        _ = await factory.AddProductAsync(world.Tenant, "POS-1", "Coffee", 2m, "8000000000001");
        var body = new
        {
            company_name = "Bar Rossi",
            vat_number = "IT01234567890",
            address = new { street = "Via Roma", postal_code = "20100", city = "Milano" },
        };

        using var nameless = await client.PostAsJsonAsync($"{Root}/customers/quick", new { email = "x" });
        var customer = await client.CreateAsync($"{Root}/customers/quick", body);
        var again = await client.CreateAsync($"{Root}/customers/quick", body);
        using var snapshot = await client.GetAtAsync($"{Root}/catalog-snapshot?pos_terminal_id={terminal.Id()}");
        using var missing = await client.GetAtAsync($"{Root}/catalog-snapshot");
        using var hidden = await foreign.GetAtAsync($"{Root}/catalog-snapshot?pos_terminal_id={terminal.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, nameless.StatusCode);
        Assert.Equal(customer.Id(), again.Id());
        var data = await DataAsync(snapshot);
        Assert.Equal("POS-1", data.GetProperty("products")[0].GetProperty("sku").GetString());
        Assert.Equal("Bar Rossi", data.GetProperty("customers")[0].GetProperty("display_name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, hidden.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("data");

    private Task<PosWorld> SeedAsync(string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, $"{label} {suffix}");
            var other = await TestData.AddTenantAsync(ctx, $"Foreign {label} {suffix}");
            var owner = await TestData.AddUserAsync(ctx, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"{label}-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"{label}-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"{label}-foreign-{suffix}@api.test", activeTenantId: other.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:pos_terminal");
            await TestData.AddMembershipAsync(ctx, other.Id, stranger.Id, TenantRoles.Owner);
            var warehouse = new Warehouse($"W-{suffix}", "Shop");
            warehouse.AssignTenant(tenant.Id);
            _ = ctx.Set<Warehouse>().Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return new PosWorld(tenant.Id, warehouse.Id, owner.Email!, reader.Email!, denied.Email!, stranger.Email!);
        });
    }
}
