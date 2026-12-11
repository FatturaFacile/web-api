// <copyright file="InventorySerialWarrantyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventorySerialWarrantyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/serials";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task WarrantyLookup_FindsASerialByItsTextOrByItsRecord_AndTheRecordWins()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var number = $"SN-{Guid.NewGuid():N}";
        var other = $"SN-{Guid.NewGuid():N}";
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, number, s => s.SetWarranty(Today.AddDays(-5), Today.AddDays(30)));
        _ = await factory.AddSerialAsync(world.Tenant, stock.ItemA, other);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var byNumber = await reader.GetAtAsync($"{Root}/warranty-lookup?serial_number={number}");
        using var byId = await reader.GetAtAsync($"{Root}/warranty-lookup?id={id}");
        using var both = await reader.GetAtAsync($"{Root}/warranty-lookup?id={id}&serial_number={other}");

        Assert.Equal(HttpStatusCode.OK, byNumber.StatusCode);
        var data = await byNumber.DataAsync();
        Assert.Equal((id.ToString(), number, true), (data.GetProperty("id").GetString(), data.GetProperty("serial_number").GetString(), data.GetProperty("warranty_active").GetBoolean()));
        Assert.Equal(id.ToString(), (await byId.DataAsync()).GetProperty("id").GetString());
        Assert.Equal(number, (await both.DataAsync()).GetProperty("serial_number").GetString());
    }

    [Fact]
    public async Task WarrantyLookup_NeedsAnIdOrASerialNumber_AndFindsOnlyOwnSerials()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var other = await factory.SeedInventoryWorldAsync("SerialWarrantyOther");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var number = $"SN-{Guid.NewGuid():N}";
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, number);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var neither = await owner.GetAtAsync($"{Root}/warranty-lookup");
        using var blank = await owner.GetAtAsync($"{Root}/warranty-lookup?serial_number=%20");
        using var unknown = await owner.GetAtAsync($"{Root}/warranty-lookup?serial_number=NOPE");
        using var unknownId = await owner.GetAtAsync($"{Root}/warranty-lookup?id={Guid.NewGuid()}");
        using var badId = await owner.GetAtAsync($"{Root}/warranty-lookup?id=nope");
        using var byDenied = await denied.GetAtAsync($"{Root}/warranty-lookup?serial_number={number}");
        using var byStranger = await stranger.GetAtAsync($"{Root}/warranty-lookup?id={id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, neither.StatusCode);
        Assert.True((await neither.ReadJsonAsync()).GetProperty("errors").TryGetProperty("serial_number", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownId.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byDenied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, byStranger.StatusCode);
    }

    [Fact]
    public async Task UpdateWarranty_EndsTheWarrantyAfterTheMonths_WhenOnlyTheStartIsSent()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var plain = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}");
        var withMonths = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}", s => s.SetWarrantyMonths(12));
        var ended = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}", s => s.SetWarranty(Today.AddDays(-100), Today.AddDays(-1)));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var defaultMonths = await owner.PatchAsJsonAsync($"{Root}/{plain}/warranty", new { warranty_start_date = "2026-02-01" });
        using var serialMonths = await owner.PatchAsJsonAsync($"{Root}/{withMonths}/warranty", new { warranty_start_date = "2026-02-01" });
        using var sentMonths = await owner.PatchAsJsonAsync($"{Root}/{withMonths}/warranty", new { warranty_start_date = "2026-03-01", warranty_months = 6 });
        using var restarted = await owner.PatchAsJsonAsync($"{Root}/{ended}/warranty", new { warranty_start_date = Day(Today), warranty_months = 3 });

        Assert.Equal(HttpStatusCode.OK, defaultMonths.StatusCode);
        Assert.Equal("2028-02-01", (await defaultMonths.DataAsync()).GetProperty("warranty_end_date").GetString());
        Assert.Equal("2027-02-01", (await serialMonths.DataAsync()).GetProperty("warranty_end_date").GetString());
        var six = await sentMonths.DataAsync();
        Assert.Equal(("2026-09-01", 6), (six.GetProperty("warranty_end_date").GetString(), six.GetProperty("warranty_months").GetInt32()));
        var again = await restarted.DataAsync();
        Assert.Equal(Day(Today.AddMonths(3)), again.GetProperty("warranty_end_date").GetString());
        Assert.True(again.GetProperty("warranty_active").GetBoolean());
    }

    [Fact]
    public async Task UpdateWarranty_ChangesTheGivenFieldsOnly()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}", s =>
        {
            s.SetWarranty(Today.AddDays(-10), Today.AddDays(10));
            s.SetWarrantyTerms("Original");
            s.SetNotes("Kept");
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var untouched = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { });
        using var terms = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_terms = "Extended", warranty_end_date = Day(Today.AddDays(400)) });
        using var cleared = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_terms = (string?)null, notes = (string?)null, warranty_end_date = (string?)null });

        var before = await untouched.DataAsync();
        Assert.Equal(("Original", "Kept", Day(Today.AddDays(10))), (before.GetProperty("warranty_terms").GetString(), before.GetProperty("notes").GetString(), before.GetProperty("warranty_end_date").GetString()));
        var changed = await terms.DataAsync();
        Assert.Equal(("Extended", "Kept", Day(Today.AddDays(400))), (changed.GetProperty("warranty_terms").GetString(), changed.GetProperty("notes").GetString(), changed.GetProperty("warranty_end_date").GetString()));
        var after = await cleared.DataAsync();
        Assert.Equal(JsonValueKind.Null, after.GetProperty("warranty_terms").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("warranty_end_date").ValueKind);
    }

    [Fact]
    public async Task UpdateWarranty_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var other = await factory.SeedInventoryWorldAsync("SerialWarrantyOther");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var zero = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_months = 0 });
        using var tooLong = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_months = 241, warranty_terms = new string('t', 2001), notes = new string('n', 2001) });
        using var typed = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_months = "x", warranty_start_date = "tomorrow", warranty_end_date = 5, warranty_terms = 3, notes = 4 });
        using var reversed = await owner.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_start_date = "2026-05-01", warranty_end_date = "2026-04-01" });
        using var missing = await owner.PatchAsJsonAsync($"{Root}/{Guid.NewGuid()}/warranty", new { warranty_months = 12 });
        using var readOnly = await reader.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_months = 12 });
        using var foreign = await stranger.PatchAsJsonAsync($"{Root}/{id}/warranty", new { warranty_months = 12 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.True((await zero.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warranty_months", out _));
        var longErrors = (await tooLong.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warranty_months", "warranty_terms", "notes" })
        {
            Assert.True(longErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "warranty_months", "warranty_start_date", "warranty_end_date", "warranty_terms", "notes" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.True((await reversed.ReadJsonAsync()).GetProperty("errors").TryGetProperty("warranty_end_date", out _));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    [Fact]
    public async Task RecordWarranty_StoresTheSaleAndAnswersWithTheWarranty()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var number = $"SN-{Guid.NewGuid():N}";
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, number);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new
        {
            contact_id = customer,
            purchase_date = Day(Today.AddDays(-3)),
            purchase_value = 199.9,
            purchase_currency = "chf",
            warranty_start_date = Day(Today.AddDays(-3)),
            warranty_end_date = Day(Today.AddDays(360)),
            warranty_terms = "Two years, return to base",
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = await response.DataAsync();
        Assert.Equal((id.ToString(), number, customer.ToString(), "CHF", 199.9m), (data.GetProperty("stock_serial_number_id").GetString(), data.GetProperty("serial_number").GetString(), data.GetProperty("contact_id").GetString(), data.GetProperty("purchase_currency").GetString(), data.GetProperty("purchase_value").GetDecimal()));
        Assert.Equal(("Item A", "Two years, return to base", "active"), (data.GetProperty("item_name").GetString(), data.GetProperty("warranty_terms").GetString(), data.GetProperty("warranty").GetProperty("status").GetString()));
        Assert.Equal(0, data.GetProperty("open_repairs").GetInt32());
        using var lookup = await owner.GetAtAsync($"{InventoryTestSupport.Root}/warranties/lookup?serial_number={number}");
        Assert.Equal(customer.ToString(), (await lookup.DataAsync()).GetProperty("contact_id").GetString());
    }

    [Fact]
    public async Task RecordWarranty_KeepsThePurchaseThatIsNotSent_AndAcceptsAMinimalBody()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var first = await factory.AddContactAsync(world.Tenant, "First SA");
        var second = await factory.AddContactAsync(world.Tenant, "Second SA");
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}", s => s.RecordSale(first, Today.AddDays(-50), 10m, "EUR", "Old terms"));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var minimal = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = second, warranty_start_date = Day(Today), warranty_end_date = Day(Today) });
        using var withValue = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = second, purchase_value = 20, purchase_currency = "USD", warranty_start_date = Day(Today), warranty_end_date = Day(Today.AddDays(1)), warranty_terms = (string?)null, purchase_date = (string?)null });

        var kept = await minimal.DataAsync();
        Assert.Equal((second.ToString(), 10m, "EUR", "Old terms", Day(Today.AddDays(-50))), (kept.GetProperty("contact_id").GetString(), kept.GetProperty("purchase_value").GetDecimal(), kept.GetProperty("purchase_currency").GetString(), kept.GetProperty("warranty_terms").GetString(), kept.GetProperty("purchase_date").GetString()));
        var replaced = await withValue.DataAsync();
        Assert.Equal((20m, "USD"), (replaced.GetProperty("purchase_value").GetDecimal(), replaced.GetProperty("purchase_currency").GetString()));
        Assert.Equal(JsonValueKind.Null, replaced.GetProperty("warranty_terms").ValueKind);
        Assert.Equal(JsonValueKind.Null, replaced.GetProperty("purchase_date").ValueKind);
    }

    [Fact]
    public async Task RecordWarranty_ValidatesTheBody_AndTheAccess()
    {
        var world = await factory.SeedInventoryWorldAsync("SerialWarranty");
        var other = await factory.SeedInventoryWorldAsync("SerialWarrantyOther");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA");
        var id = await factory.AddSerialAsync(world.Tenant, stock.ItemA, $"SN-{Guid.NewGuid():N}");
        var body = new { contact_id = customer, warranty_start_date = Day(Today), warranty_end_date = Day(Today.AddDays(5)) };
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var empty = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { });
        using var invalid = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = Guid.NewGuid(), purchase_value = -1, purchase_currency = "EU", warranty_start_date = "2026-05-01", warranty_end_date = "2026-04-01", warranty_terms = new string('t', 2001) });
        using var decimals = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = customer, purchase_value = 1.234, purchase_currency = "CHF", warranty_start_date = Day(Today), warranty_end_date = Day(Today) });
        using var noCurrency = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = customer, purchase_value = 5, warranty_start_date = Day(Today), warranty_end_date = Day(Today) });
        using var typed = await owner.PutAsJsonAsync($"{Root}/{id}/warranty", new { contact_id = "x", purchase_date = "soon", purchase_value = "much", purchase_currency = 3, warranty_start_date = 1, warranty_end_date = 2, warranty_terms = 4 });
        using var missing = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}/warranty", body);
        using var readOnly = await reader.PutAsJsonAsync($"{Root}/{id}/warranty", body);
        using var noModule = await denied.PutAsJsonAsync($"{Root}/{id}/warranty", body);
        using var foreign = await stranger.PutAsJsonAsync($"{Root}/{id}/warranty", body);

        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "contact_id", "warranty_start_date", "warranty_end_date" })
        {
            Assert.True(emptyErrors.TryGetProperty(field, out _), field);
        }

        var invalidErrors = (await invalid.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "contact_id", "purchase_value", "purchase_currency", "warranty_end_date", "warranty_terms" })
        {
            Assert.True(invalidErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, decimals.StatusCode);
        Assert.True((await decimals.ReadJsonAsync()).GetProperty("errors").TryGetProperty("purchase_value", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noCurrency.StatusCode);
        Assert.True((await noCurrency.ReadJsonAsync()).GetProperty("errors").TryGetProperty("purchase_currency", out _));
        var typedErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "contact_id", "purchase_date", "purchase_value", "purchase_currency", "warranty_start_date", "warranty_end_date", "warranty_terms" })
        {
            Assert.True(typedErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, noModule.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
