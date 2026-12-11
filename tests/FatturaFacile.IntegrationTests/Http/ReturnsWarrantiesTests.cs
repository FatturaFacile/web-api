// <copyright file="ReturnsWarrantiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The warranty registry.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ReturnsWarrantiesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Warranties = Root + "/warranties";

    [Fact]
    public async Task Warranty_IsRegisteredShownAndChecked()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.Customer, invoice_id = world.Invoice, serial_number = " SN-100 ", lot_number = "LOT-7", starts_on = Day(Today.AddDays(-10)), ends_on = Day(Today.AddDays(20)), coverage_type = "parts", coverage_terms = "Parts only" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.Id();
        using var shown = await client.GetAtAsync($"{Warranties}/{id}");
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        using var today = await client.GetAtAsync($"{Warranties}/{id}/validity");
        using var early = await client.GetAtAsync($"{Warranties}/{id}/validity?on={Day(Today.AddDays(-11))}");
        using var late = await client.GetAtAsync($"{Warranties}/{id}/validity?on={Day(Today.AddDays(21))}");
        using var last = await client.GetAtAsync($"{Warranties}/{id}/validity?on={Day(Today.AddDays(20))}");
        using var badDate = await client.GetAtAsync($"{Warranties}/{id}/validity?on=tomorrow");
        using var missing = await client.GetAtAsync($"{Warranties}/{Guid.NewGuid()}");
        using var missingValidity = await client.GetAtAsync($"{Warranties}/{Guid.NewGuid()}/validity");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);
        Assert.Equal(("Returned router", world.Product.ToString(), "Acme Returns", "SN-100", "LOT-7"), (data.GetProperty("product_name").GetString(), data.GetProperty("product_id").GetString(), data.GetProperty("customer_name").GetString(), data.GetProperty("serial_number").GetString(), data.GetProperty("lot_number").GetString()));
        Assert.Equal((world.Invoice.ToString(), "parts", "Parts only", "active", Day(Today.AddDays(-10)), Day(Today.AddDays(20))), (data.GetProperty("invoice_id").GetString(), data.GetProperty("coverage_type").GetString(), data.GetProperty("coverage_terms").GetString(), data.GetProperty("status").GetString(), data.GetProperty("starts_on").GetString(), data.GetProperty("ends_on").GetString()));
        Assert.StartsWith("RET-", data.GetProperty("product_sku").GetString(), StringComparison.Ordinal);
        Assert.Equal((true, JsonValueKind.Null, 20), (data.GetProperty("validity").GetProperty("valid").GetBoolean(), data.GetProperty("validity").GetProperty("reason").ValueKind, data.GetProperty("validity").GetProperty("days_left").GetInt32()));
        Assert.Equal(id, shownData.Id());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal((true, Day(Today), 20), Validity(await today.ReadJsonAsync()));
        Assert.Equal((false, Day(Today.AddDays(-11)), 0, "not_started"), Reason(await early.ReadJsonAsync()));
        Assert.Equal((false, Day(Today.AddDays(21)), 0, "expired"), Reason(await late.ReadJsonAsync()));
        Assert.Equal((true, Day(Today.AddDays(20)), 0), Validity(await last.ReadJsonAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["on"]), (badDate.StatusCode, await badDate.ErrorKeysAsync()));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (missing.StatusCode, missingValidity.StatusCode));
        Assert.Equal("warranty_not_found", await missing.ProblemCodeAsync());
    }

    [Fact]
    public async Task Warranty_NamesAPersonCustomerAndDefaultsToFullCoverage()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyPerson");
        var person = await factory.AddPersonAsync(world.Tenant, "Maria", "Rossi");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = person, lot_number = "LOT-1", starts_on = Day(Today), ends_on = Day(Today.AddDays(5)) });
        var data = (await created.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("Maria Rossi", "full", JsonValueKind.Null, JsonValueKind.Null), (data.GetProperty("customer_name").GetString(), data.GetProperty("coverage_type").GetString(), data.GetProperty("serial_number").ValueKind, data.GetProperty("invoice_id").ValueKind));
    }

    [Fact]
    public async Task Warranty_RefusesWhatDoesNotBelongToTheCompanyAndDuplicateSerials()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyRefs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var dates = new { starts_on = Day(Today), ends_on = Day(Today.AddDays(30)) };

        using var foreignProduct = await client.PostAsJsonAsync(Warranties, new { product_id = world.ForeignProduct, contact_id = world.Customer, serial_number = "S", dates.starts_on, dates.ends_on });
        using var unknownProduct = await client.PostAsJsonAsync(Warranties, new { product_id = Guid.NewGuid(), contact_id = world.Customer, serial_number = "S", dates.starts_on, dates.ends_on });
        using var foreignCustomer = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.ForeignCustomer, serial_number = "S", dates.starts_on, dates.ends_on });
        using var wrongInvoice = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.OtherCustomer, invoice_id = world.Invoice, serial_number = "S", dates.starts_on, dates.ends_on });
        using var first = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.Customer, serial_number = "SN-DUP", dates.starts_on, dates.ends_on });
        using var duplicate = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.OtherCustomer, serial_number = "SN-DUP", dates.starts_on, dates.ends_on });
        var firstId = (await first.ReadJsonAsync()).GetProperty("data").Id();
        using var voided = await client.PostAsJsonAsync($"{Warranties}/{firstId}/void", new { reason = "Sold unit returned" });
        using var again = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.OtherCustomer, serial_number = "SN-DUP", dates.starts_on, dates.ends_on });

        Assert.Equal(["product_id"], await foreignProduct.ErrorKeysAsync());
        Assert.Equal(["product_id"], await unknownProduct.ErrorKeysAsync());
        Assert.Equal(["contact_id"], await foreignCustomer.ErrorKeysAsync());
        Assert.Equal(["invoice_id"], await wrongInvoice.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["serial_number"]), (duplicate.StatusCode, await duplicate.ErrorKeysAsync()));
        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
    }

    [Fact]
    public async Task Warranty_ValidatesItsFields()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        async Task<string[]> KeysAsync(object body)
        {
            using var response = await client.PostAsJsonAsync(Warranties, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            return await response.ErrorKeysAsync();
        }

        var valid = new { product_id = world.Product, contact_id = world.Customer, serial_number = "S-1", starts_on = Day(Today), ends_on = Day(Today.AddDays(1)) };

        Assert.Equal(["contact_id", "ends_on", "lot_number", "product_id", "serial_number", "starts_on"], await KeysAsync(new { }));
        Assert.Equal(["ends_on"], await KeysAsync(new { valid.product_id, valid.contact_id, valid.serial_number, valid.starts_on, ends_on = Day(Today.AddDays(-1)) }));
        Assert.Equal(["coverage_type"], await KeysAsync(new { valid.product_id, valid.contact_id, valid.serial_number, valid.starts_on, valid.ends_on, coverage_type = "total" }));
        Assert.Equal(["contact_id", "ends_on", "invoice_id", "starts_on"], await KeysAsync(new { valid.product_id, contact_id = "nobody", invoice_id = 5, valid.serial_number, starts_on = "01/02/2026", ends_on = "soon" }));
        Assert.Equal(["lot_number", "serial_number"], await KeysAsync(new { valid.product_id, valid.contact_id, valid.starts_on, valid.ends_on }));
    }

    [Fact]
    public async Task Warranty_ChangesItsPeriodAndCoverageUntilItIsVoided()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyChange");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await client.RegisterWarrantyAsync(world, "SN-CH", Today, Today.AddDays(30));

        using var coverage = await client.PutAsJsonAsync($"{Warranties}/{id}", new { coverage_type = "labor", coverage_terms = "Labour only" });
        var coverageData = (await coverage.ReadJsonAsync()).GetProperty("data");
        using var cleared = await client.PutAsJsonAsync($"{Warranties}/{id}", new { coverage_terms = (string?)null });
        var clearedData = (await cleared.ReadJsonAsync()).GetProperty("data");
        using var period = await client.PutAsJsonAsync($"{Warranties}/{id}", new { starts_on = Day(Today.AddDays(1)), ends_on = Day(Today.AddDays(60)) });
        var periodData = (await period.ReadJsonAsync()).GetProperty("data");
        using var endEarly = await client.PutAsJsonAsync($"{Warranties}/{id}", new { ends_on = Day(Today.AddDays(-5)) });
        using var invalid = await client.PutAsJsonAsync($"{Warranties}/{id}", new { starts_on = (string?)null, coverage_type = "none" });
        using var missing = await client.PutAsJsonAsync($"{Warranties}/{Guid.NewGuid()}", new { coverage_type = "full" });
        using var noReason = await client.PostAsJsonAsync($"{Warranties}/{id}/void", new { });
        using var voided = await client.PostAsJsonAsync($"{Warranties}/{id}/void", new { reason = "Registered by mistake" });
        var voidedData = (await voided.ReadJsonAsync()).GetProperty("data");
        using var voidAgain = await client.PostAsJsonAsync($"{Warranties}/{id}/void", new { reason = "Twice" });
        using var changeVoid = await client.PutAsJsonAsync($"{Warranties}/{id}", new { coverage_type = "full" });
        using var voidMissing = await client.PostAsJsonAsync($"{Warranties}/{Guid.NewGuid()}/void", new { reason = "None" });
        using var validity = await client.GetAtAsync($"{Warranties}/{id}/validity");

        Assert.Equal(("labor", "Labour only"), (coverageData.GetProperty("coverage_type").GetString(), coverageData.GetProperty("coverage_terms").GetString()));
        Assert.Equal(("labor", JsonValueKind.Null), (clearedData.GetProperty("coverage_type").GetString(), clearedData.GetProperty("coverage_terms").ValueKind));
        Assert.Equal((Day(Today.AddDays(1)), Day(Today.AddDays(60))), (periodData.GetProperty("starts_on").GetString(), periodData.GetProperty("ends_on").GetString()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["ends_on"]), (endEarly.StatusCode, await endEarly.ErrorKeysAsync()));
        Assert.Equal(["coverage_type", "starts_on"], await invalid.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(["reason"], await noReason.ErrorKeysAsync());
        Assert.Equal(("void", "Registered by mistake", false, "void"), (voidedData.GetProperty("status").GetString(), voidedData.GetProperty("void_reason").GetString(), voidedData.GetProperty("validity").GetProperty("valid").GetBoolean(), voidedData.GetProperty("validity").GetProperty("reason").GetString()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["status"]), (voidAgain.StatusCode, await voidAgain.ErrorKeysAsync()));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["status"]), (changeVoid.StatusCode, await changeVoid.ErrorKeysAsync()));
        Assert.Equal(HttpStatusCode.NotFound, voidMissing.StatusCode);
        Assert.Equal("void", (await validity.ReadJsonAsync()).GetProperty("data").GetProperty("reason").GetString());
    }

    [Fact]
    public async Task Warranties_AreListedByEndDateWithTheirFilters()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var soon = await client.RegisterWarrantyAsync(world, "SN-SOON", Today.AddDays(-30), Today.AddDays(10));
        var later = await client.RegisterWarrantyAsync(world, "SN-LATER", Today.AddDays(-30), Today.AddDays(200));
        var expired = await client.RegisterWarrantyAsync(world, "SN-OLD", Today.AddDays(-400), Today.AddDays(-5));
        using var otherProduct = await client.PostAsJsonAsync(Warranties, new { product_id = world.Product, contact_id = world.OtherCustomer, lot_number = "LOT-ALPHA", starts_on = Day(Today), ends_on = Day(Today.AddDays(400)) });
        var lotId = (await otherProduct.ReadJsonAsync()).GetProperty("data").Id();
        using var voided = await client.PostAsJsonAsync($"{Warranties}/{later}/void", new { reason = "Refunded" });

        async Task<string[]> IdsAsync(string query)
        {
            using var response = await client.GetAtAsync(Warranties + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.Id())];
        }

        Assert.Equal([expired, soon, later, lotId], await IdsAsync(string.Empty));
        Assert.Equal([soon], await IdsAsync("?expiring=30"));
        Assert.Equal([soon], await IdsAsync("?expiring=30&status=active"));
        Assert.Equal([expired], await IdsAsync("?expired=true"));
        Assert.Equal([expired, soon, later, lotId], await IdsAsync("?expired=false"));
        Assert.Equal([later], await IdsAsync("?status=void"));
        Assert.Equal([expired, soon, lotId], await IdsAsync("?status=active"));
        Assert.Equal([soon], await IdsAsync("?search=sn-soon"));
        Assert.Equal([lotId], await IdsAsync("?search=alpha"));
        Assert.Equal([expired, soon, later], await IdsAsync($"?contact_id={world.Customer}"));
        Assert.Equal([lotId], await IdsAsync($"?contact_id={world.OtherCustomer}"));
        Assert.Equal(4, (await IdsAsync($"?product_id={world.Product}")).Length);
        Assert.Empty(await IdsAsync($"?product_id={Guid.NewGuid()}"));
        Assert.Equal([lotId, later], await IdsAsync("?sort_by=ends_on&sort_dir=desc&per_page=2"));
    }

    [Fact]
    public async Task Warranties_ListRefusesBadFiltersAndPagesTheResult()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyPaging");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.RegisterWarrantyAsync(world, "SN-P1", Today, Today.AddDays(10));
        _ = await client.RegisterWarrantyAsync(world, "SN-P2", Today, Today.AddDays(20));
        _ = await client.RegisterWarrantyAsync(world, "SN-P3", Today, Today.AddDays(30));

        using var paged = await client.GetAtAsync(Warranties + "?per_page=2&page=2");
        var body = await paged.ReadJsonAsync();
        using var bad = await client.GetAtAsync(Warranties + "?status=gone&product_id=x&contact_id=y&expiring=0&expired=maybe&search=" + new string('s', 101));
        using var tooFar = await client.GetAtAsync(Warranties + "?expiring=3651");

        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Equal(1, body.GetProperty("data").GetArrayLength());
        Assert.Equal(3, body.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, ["contact_id", "expired", "expiring", "product_id", "search", "status"]), (bad.StatusCode, await bad.ErrorKeysAsync()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooFar.StatusCode);
    }

    [Fact]
    public async Task Warranties_AreScopedToTheCompanyAndGuardedByTheModuleAccess()
    {
        var world = await factory.SeedReturnsWorldAsync("RetWarrantyAccess");
        var other = await factory.SeedReturnsWorldAsync("RetWarrantyOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await owner.RegisterWarrantyAsync(world, "SN-ACC", Today, Today.AddDays(30));
        var body = new { product_id = world.Product, contact_id = world.Customer, serial_number = "SN-X", starts_on = Day(Today), ends_on = Day(Today.AddDays(2)) };

        async Task<HttpStatusCode[]> TryAsync(HttpClient client) =>
        [
            (await client.GetAtAsync(Warranties)).StatusCode,
            (await client.GetAtAsync($"{Warranties}/{id}")).StatusCode,
            (await client.GetAtAsync($"{Warranties}/{id}/validity")).StatusCode,
            (await client.PostAsJsonAsync(Warranties, body)).StatusCode,
            (await client.PutAsJsonAsync($"{Warranties}/{id}", new { coverage_type = "full" })).StatusCode,
            (await client.PostAsJsonAsync($"{Warranties}/{id}/void", new { reason = "No" })).StatusCode,
        ];

        using var foreignShow = await stranger.GetAtAsync($"{Warranties}/{id}");
        using var foreignVoid = await stranger.PostAsJsonAsync($"{Warranties}/{id}/void", new { reason = "Hostile" });
        using var foreignList = await stranger.GetAtAsync(Warranties);

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.OK, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.Forbidden], await TryAsync(reader));
        Assert.Equal(Enumerable.Repeat(HttpStatusCode.Forbidden, 6), await TryAsync(denied));
        Assert.Equal(Enumerable.Repeat(HttpStatusCode.Unauthorized, 6), await TryAsync(anonymous));
        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound), (foreignShow.StatusCode, foreignVoid.StatusCode));
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    private static (bool Valid, string CheckedOn, int DaysLeft) Validity(JsonElement body)
    {
        var data = body.GetProperty("data");
        return (data.GetProperty("valid").GetBoolean(), data.GetProperty("checked_on").GetString()!, data.GetProperty("days_left").GetInt32());
    }

    private static (bool Valid, string CheckedOn, int DaysLeft, string Reason) Reason(JsonElement body)
    {
        var data = body.GetProperty("data");
        return (data.GetProperty("valid").GetBoolean(), data.GetProperty("checked_on").GetString()!, data.GetProperty("days_left").GetInt32(), data.GetProperty("reason").GetString()!);
    }
}
