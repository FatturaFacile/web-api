// <copyright file="ReturnableItemsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// HTTP integration tests of the returnable transport items.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class ReturnableItemsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rti = "/api/v1/rti";

    private const string Portal = "/api/v1/public/rti-portal";

    /// <summary>A serialized unit goes out, cannot go out twice, comes back and is sanitized.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SerializedUnit_DispatchReturnAndSanitize()
    {
        var world = await factory.SeedInvoicingWorldAsync("RtiSerial");
        var customer = await factory.AddContactAsync(world.Tenant, "Tank user SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var type = await PostCreatedAsync(client, $"{Rti}/container-types", Type("IBC-1000", "ibc_tank", "serialized", requiresSanitation: true));
        var unit = await PostCreatedAsync(client, $"{Rti}/units", new { rti_container_type_id = type.Id(), serial_number = "IBC-0001" });

        _ = await PostCreatedAsync(client, $"{Rti}/movements/dispatch", Move(customer, new { unit = "IBC-0001" }));
        using var twice = await client.PostJsonAsync($"{Rti}/movements/dispatch", Move(customer, new { unit = "IBC-0001" }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);

        _ = await PostCreatedAsync(client, $"{Rti}/movements/return", Move(customer, new { unit = "IBC-0001" }));
        var returned = await DataAsync(client, $"{Rti}/units/{unit.Id()}");
        Assert.Equal("returned_pending_sanitation", returned.GetProperty("status").GetString());
        Assert.Equal(1, (await DataAsync(client, $"{Rti}/sanitation/queue")).GetArrayLength());

        var cycle = await PostCreatedAsync(client, $"{Rti}/sanitation/cycles", new { rti_serialized_unit_id = unit.Id(), cycle_type = "standard_wash" });
        using var completed = await client.PostJsonAsync($"{Rti}/sanitation/cycles/{cycle.Id()}/complete", new { outcome = "passed" });
        _ = await completed.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal("available_clean", (await DataAsync(client, $"{Rti}/units/{unit.Id()}")).GetProperty("status").GetString());
    }

    /// <summary>Pallets are charged a deposit, billed past their free days and invoiced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PoolPallets_DepositDemurrageAndInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("RtiPool");
        var customer = await factory.AddContactAsync(world.Tenant, "Pallet user SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var type = await PostCreatedAsync(client, $"{Rti}/container-types", Type("EUR1", "epal_eur1", "pool_quantitative", requiresSanitation: false));
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        _ = await PostCreatedAsync(client, $"{Rti}/movements/dispatch", Move(customer, new { container_type_id = type.Id(), quantity = 10m }, today.AddDays(-40)));

        var balances = await DataAsync(client, $"{Rti}/balances?counterparty_id={customer}");
        Assert.Equal(10m, balances[0].GetProperty("quantity_in_custody").GetDecimal());
        var deposits = await DataAsync(client, $"{Rti}/deposits/balances");
        Assert.Equal(100m, deposits[0].GetProperty("open_amount").GetDecimal());

        var run = new { period_start = Iso(today.AddDays(-40)), period_end = Iso(today) };
        var drafts = await PostCreatedAsync(client, $"{Rti}/billings/generate", run);
        Assert.Equal(300m, drafts[0].GetProperty("total_amount").GetDecimal());
        var billing = $"{Rti}/billings/{drafts[0].Id()}";

        using var early = await client.PostJsonAsync($"{billing}/invoice", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        using var approved = await client.PostJsonAsync($"{billing}/approve", new { });
        _ = await approved.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var invoiced = await client.PostJsonAsync($"{billing}/invoice", new { });
        var data = (await invoiced.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data");
        Assert.Equal("invoiced", data.GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(data.GetProperty("generated_invoice_number").GetString()));
    }

    /// <summary>Lost containers keep the deposit and prepare a buyout.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task LostPallets_PrepareABuyoutNetOfTheDeposit()
    {
        var world = await factory.SeedInvoicingWorldAsync("RtiLost");
        var customer = await factory.AddContactAsync(world.Tenant, "Careless SA");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var type = await PostCreatedAsync(client, $"{Rti}/container-types", Type("EUR1", "epal_eur1", "pool_quantitative", requiresSanitation: false));
        _ = await PostCreatedAsync(client, $"{Rti}/movements/dispatch", Move(customer, new { container_type_id = type.Id(), quantity = 4m }));

        var lost = await PostCreatedAsync(client, $"{Rti}/movements/lost", Move(customer, new { container_type_id = type.Id(), quantity = 2m }));

        var billing = lost.GetProperty("billings")[0];
        Assert.Equal("lost_asset_buyout", billing.GetProperty("billing_type").GetString());
        Assert.Equal(20m, billing.GetProperty("total_amount").GetDecimal());
    }

    /// <summary>The mailed link shows the statement and accepts a pickup request; a forged one is unknown.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Portal_ShowsTheStatementAndTakesAPickupRequest()
    {
        var world = await factory.SeedInvoicingWorldAsync("RtiPortal");
        var customer = await factory.AddContactAsync(world.Tenant, "Portal user SA", configure: c => c.SetChannels("portal@example.test", phone: null));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var type = await PostCreatedAsync(client, $"{Rti}/container-types", Type("EUR1", "epal_eur1", "pool_quantitative", requiresSanitation: false));
        _ = await PostCreatedAsync(client, $"{Rti}/movements/dispatch", Move(customer, new { container_type_id = type.Id(), quantity = 5m }));

        using var sent = await client.PostJsonAsync($"{Rti}/statements/customer/{customer}/send", new { });
        var link = (await sent.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").GetProperty("portal_url").GetString()!;
        var token = link[(link.LastIndexOf('/') + 1)..];
        using var anonymous = factory.CreateClient();

        Assert.Equal(5m, (await DataAsync(anonymous, $"{Portal}/{token}")).GetProperty("total_quantity").GetDecimal());
        var request = new
        {
            requested_pickup_date = Iso(DateOnly.FromDateTime(DateTime.UtcNow).AddDays(3)),
            items = new[] { new { container_type_id = type.Id(), quantity = 5m } },
        };
        var created = await PostCreatedAsync(anonymous, $"{Portal}/{token}/pickup-requests", request);
        Assert.Equal("portal", created.GetProperty("requested_via").GetString());
        Assert.Equal(1, (await DataAsync(client, $"{Rti}/pickup-requests?open_only=true")).GetArrayLength());
        using var scheduled = await client.PostJsonAsync($"{Rti}/pickup-requests/{created.Id()}/schedule", new { scheduled_for = request.requested_pickup_date });
        _ = await scheduled.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(1, (await DataAsync(client, $"{Rti}/dashboard")).GetProperty("scheduled_pickups").GetInt32());

        using var forged = await anonymous.GetAtAsync($"{Portal}/{new string('a', 48)}");
        Assert.Equal(HttpStatusCode.NotFound, forged.StatusCode);
    }

    private static object Type(string code, string category, string tracking, bool requiresSanitation) => new
    {
        code,
        name = code,
        category,
        tracking_mode = tracking,
        currency = "EUR",
        default_free_days = 10,
        default_daily_demurrage_rate = 1m,
        replacement_value = 20m,
        deposit_amount = 10m,
        requires_sanitation_on_return = requiresSanitation,
    };

    private static object Move(Guid customer, object item, DateOnly? on = null) => new
    {
        counterparty_type = "customer",
        counterparty_id = customer,
        movement_date = on is { } day ? Iso(day) : null,
        items = new[] { item },
    };

    private static string Iso(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
