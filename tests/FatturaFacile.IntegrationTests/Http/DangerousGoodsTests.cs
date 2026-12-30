// <copyright file="DangerousGoodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Dangerous goods: catalogue, profiles, loads, safety data sheets and ledger, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DangerousGoodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Adr = "/api/v1/adr";

    /// <summary>A company entry is added, changed, searched and deleted; a global one is read only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_KeepsCompanyEntries()
    {
        var world = await factory.SeedSdiWorldAsync("AdrCatalog");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PostJsonAsync(Adr + "/un-catalog", new { un_number = "12" });
        using var created = await client.PostJsonAsync(Adr + "/un-catalog", Entry("9999"));
        var id = (await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var duplicate = await client.PostJsonAsync(Adr + "/un-catalog", Entry("9999"));
        using var updated = await client.PutJsonAsync($"{Adr}/un-catalog/{id}", new { transport_category = 3 });
        using var found = await client.GetAtAsync(Adr + "/un-catalog?q=9999");
        using var globals = await client.GetAtAsync(Adr + "/un-catalog?q=1203");
        var global = (await globals.DataAsync())[0].GetProperty("id").GetGuid();
        using var readOnly = await client.DeleteAtAsync($"{Adr}/un-catalog/{global}");
        using var rules = await client.GetAtAsync(Adr + "/mixed-loading-rules");
        using var deleted = await client.DeleteAtAsync($"{Adr}/un-catalog/{id}");
        using var gone = await client.GetAtAsync($"{Adr}/un-catalog/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(3, (await updated.DataAsync()).GetProperty("transport_category").GetInt32());
        Assert.Equal(1, (await found.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, readOnly.StatusCode);
        Assert.NotEqual(0, (await rules.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A delivery note above 1,000 points asks for driver and vehicle and prints the instructions.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DeliveryNote_IsEvaluatedAndAssigned()
    {
        var world = await factory.SeedSdiWorldAsync("AdrLoad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await DangerousProductAsync(client, world.Tenant, "ADR-PETROL");
        var note = await DeliveryNoteAsync(world.Tenant, world.Customer, product, 500m);
        using var driver = await client.PostJsonAsync(Adr + "/drivers", new { driver_name = "Mario Rossi", cfp_adr_number = "CFP1", cfp_adr_classes = new[] { "base" }, cfp_adr_expiry_date = "2099-01-01" });
        var driverId = (await driver.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var vehicle = await client.PostJsonAsync(Adr + "/vehicles", new { license_plate = "AB123CD", has_orange_plates = true, has_adr_equipment_kit = true, tunnel_permit_category = "C" });
        var vehicleId = (await vehicle.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();

        using var summary = await client.GetAtAsync($"/api/v1/ddt/{note}/adr-summary?language=en");
        using var assigned = await client.PutJsonAsync($"/api/v1/ddt/{note}/adr-assignment", new { driver_certificate_id = driverId, vehicle_profile_id = vehicleId });
        using var simulated = await client.PostJsonAsync(Adr + "/calculate-simulation", new { items = new[] { new { product_id = product, quantity = 10 } } });
        using var pdf = await client.GetAtAsync($"/api/v1/ddt/{note}/adr-instructions-pdf");
        using var drivers = await client.GetAtAsync(Adr + "/drivers");
        using var renamed = await client.PutJsonAsync($"{Adr}/drivers/{driverId}", new { driver_name = "Luigi Verdi" });
        using var removed = await client.DeleteAtAsync($"{Adr}/vehicles/{vehicleId}");

        var evaluation = await summary.DataAsync();
        Assert.Equal(1500m, evaluation.GetProperty("points").GetProperty("total_points").GetDecimal());
        Assert.False(evaluation.GetProperty("points").GetProperty("is_1000_points_exempt").GetBoolean());
        Assert.False(evaluation.GetProperty("driver").GetProperty("valid").GetBoolean());
        var after = await assigned.DataAsync();
        Assert.True(after.GetProperty("driver").GetProperty("valid").GetBoolean());
        Assert.True(after.GetProperty("vehicle").GetProperty("valid").GetBoolean());
        Assert.Equal(30m, (await simulated.DataAsync()).GetProperty("points").GetProperty("total_points").GetDecimal());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Equal(1, (await drivers.DataAsync()).GetArrayLength());
        Assert.Equal("Luigi Verdi", (await renamed.DataAsync()).GetProperty("driver_name").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
    }

    /// <summary>A revision is uploaded, published to the buyers and recorded in the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SafetyDataSheet_IsPublishedAndRecorded()
    {
        var world = await factory.SeedSdiWorldAsync("AdrSds");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var product = await DangerousProductAsync(client, world.Tenant, "ADR-SDS");
        _ = await DeliveryNoteAsync(world.Tenant, world.Customer, product, 1m, issued: true);
        using var form = new MultipartFormDataContent
        {
            { new ByteArrayContent("%PDF-1.4 test"u8.ToArray()) { Headers = { ContentType = new("application/pdf") } }, "file", "sds.pdf" },
            { new StringContent("it"), "language" },
            { new StringContent("2026-01-10"), "revision_date" },
            { new StringContent("1"), "reach_compliant" },
        };

        using var uploaded = await client.PostAsync(new Uri($"/api/v1/products/{product}/sds-revisions", UriKind.Relative), form);
        var revision = (await uploaded.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();
        using var audience = await client.GetAtAsync($"/api/v1/sds-revisions/{revision}/audience");
        using var unconfirmed = await client.PostJsonAsync($"/api/v1/sds-revisions/{revision}/publish", new { confirm = false });
        using var published = await client.PostJsonAsync($"/api/v1/sds-revisions/{revision}/publish", new { confirm = true });
        using var again = await client.PostJsonAsync($"/api/v1/sds-revisions/{revision}/publish", new { confirm = true });
        using var manual = await client.PostJsonAsync("/api/v1/sds-deliveries/manual-send", new { customer_id = world.Customer, product_id = product });
        using var ledger = await client.GetAtAsync($"/api/v1/sds-deliveries?product_id={product}");
        using var csv = await client.GetAtAsync("/api/v1/sds-deliveries/export?format=csv");
        using var revisions = await client.GetAtAsync($"/api/v1/products/{product}/sds-revisions");

        Assert.Equal(1, (await audience.DataAsync()).GetProperty("eligible_customers").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfirmed.StatusCode);
        Assert.Equal("active", (await published.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, manual.StatusCode);
        Assert.Equal(2, (await ledger.DataAsync()).GetArrayLength());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Equal(1, (await revisions.DataAsync()).GetArrayLength());
    }

    private static object Entry(string number) => new
    {
        un_number = number,
        proper_shipping_name_it = "Prova",
        proper_shipping_name_de = "Test",
        proper_shipping_name_fr = "Essai",
        proper_shipping_name_en = "Trial",
        hazard_class = "3",
        labels = new[] { "3" },
        transport_category = 2,
        quantity_basis = "l",
    };

    private async Task<Guid> DangerousProductAsync(HttpClient client, Guid tenant, string sku)
    {
        var product = await factory.AddProductAsync(tenant, sku, "Petrol");
        using var search = await client.GetAtAsync(Adr + "/un-catalog?q=1203");
        var entry = (await search.DataAsync())[0].GetProperty("id").GetGuid();
        using var saved = await client.PutJsonAsync($"/api/v1/products/{product}/dangerous-profile", new
        {
            is_dangerous_good = true,
            adr_un_catalog_id = entry,
            content_per_unit = 1,
            content_unit = "l",
            ufi_code = "N1QS-U5A2-9009-2U5H",
        });
        JsonElement data = await saved.DataAsync();
        Assert.True(data.GetProperty("is_dangerous_good").GetBoolean());
        using var shown = await client.GetAtAsync($"/api/v1/products/{product}/dangerous-profile");
        Assert.Equal("1203", (await shown.DataAsync()).GetProperty("catalog_entry").GetProperty("un_number").GetString());
        return product;
    }

    private Task<Guid> DeliveryNoteAsync(Guid tenant, Guid contact, Guid product, decimal quantity, bool issued = false) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var note = new DeliveryNote(contact, "DDT-" + Guid.NewGuid().ToString("N")[..8], today);
            note.AssignTenant(tenant);
            if (issued)
            {
                note.Issue(DateTime.UtcNow, DateTime.UtcNow);
            }

            var item = new DeliveryNoteItem(note.Id, "Petrol", quantity, 1m, 22m);
            item.AssignTenant(tenant);
            item.SetReferences(salesOrderItemId: null, product);
            _ = ctx.Add(note);
            _ = ctx.Add(item);
            _ = await ctx.SaveChangesAsync();
            return note.Id;
        });
}
