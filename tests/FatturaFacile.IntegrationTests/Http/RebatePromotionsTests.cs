// <copyright file="RebatePromotionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The trade promotions: creation and validation, change and switching on and off, deletion, the list with its state filter, the
/// dashboard counters, and the access and isolation rules.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RebatePromotionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/rebates/promotions";

    private static DateOnly Today => RebatesTestSupport.Today;

    [Fact]
    public async Task Create_StoresThePromotionWithItsState_AndRefusesInvalidForms()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPromoCreate");
        var customer = await factory.AddContactAsync(world.Tenant, "Promo Customer");
        var product = await factory.AddProductAsync(world.Tenant, "PROMO-SKU");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            code = new string('c', 41),
            name = new string('n', 161),
            discount_type = "other",
            discount_value = 0,
            product_id = Guid.NewGuid(),
            contact_id = Guid.NewGuid(),
            min_quantity = 0,
            starts_on = Today.Day(),
            ends_on = Today.AddDays(-1).Day(),
            notes = new string('x', 2001),
        });
        using var percent = await client.PostAsJsonAsync(Root, Body("PCT", "percentage", 101));
        using var typed = await client.PostAsJsonAsync(Root, new { code = "TYPED", name = "Typed", discount_type = "percentage", discount_value = "lots", starts_on = "soon", ends_on = Today.Day() });
        using var created = await client.PostAsJsonAsync(Root, new
        {
            code = " SPR-1 ".Trim(),
            name = "Spring promotion",
            discount_type = "percentage",
            discount_value = 15,
            product_id = product,
            contact_id = customer,
            min_quantity = 5,
            starts_on = Today.AddDays(-5).Day(),
            ends_on = Today.AddDays(5).Day(),
            notes = "Seasonal",
        });
        using var duplicate = await client.PostAsJsonAsync(Root, Body("SPR-1", "fixed_amount", 4));
        var promotion = await created.ReportDataAsync();
        var id = promotion.GetProperty("id").GetString();
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        using var unknown = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "discount_type", "discount_value", "starts_on", "ends_on");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("code", "name", "discount_type", "discount_value", "product_id", "contact_id", "min_quantity", "ends_on", "notes");
        (await percent.ReadJsonAsync()).AssertErrors("discount_value");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        (await typed.ReadJsonAsync()).AssertErrors("discount_value", "starts_on");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("SPR-1", "Spring promotion", "percentage", "active", true, "Seasonal"), (promotion.GetProperty("code").GetString(), promotion.GetProperty("name").GetString(), promotion.GetProperty("discount_type").GetString(), promotion.GetProperty("state").GetString(), promotion.GetProperty("is_active").GetBoolean(), promotion.GetProperty("notes").GetString()));
        Assert.Equal((15m, 5m, product.ToString(), customer.ToString()), (promotion.Money("discount_value"), promotion.Money("min_quantity"), promotion.GetProperty("product_id").GetString(), promotion.GetProperty("contact_id").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        (await duplicate.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(id, (await shown.ReportDataAsync()).GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesTheFieldsSent_SwitchesThePromotionOffAndOn_AndKeepsItsRules()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPromoUpdate");
        var customer = await factory.AddContactAsync(world.Tenant, "Update Customer");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync(Root, new { code = "UPD-1", name = "Update", discount_type = "percentage", discount_value = 10, contact_id = customer, starts_on = Today.AddDays(-2).Day(), ends_on = Today.AddDays(2).Day() });
        using var other = await client.PostAsJsonAsync(Root, Body("UPD-2", "fixed_amount", 3));
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();
        var path = $"{Root}/{id}";

        using var off = await client.PutAsJsonAsync(path, new { is_active = false });
        using var renamed = await client.PutAsJsonAsync(path, new { code = "UPD-1", name = "Renamed", is_active = true });
        using var taken = await client.PutAsJsonAsync(path, new { code = "UPD-2" });
        using var backwards = await client.PutAsJsonAsync(path, new { ends_on = Today.AddDays(-9).Day() });
        using var huge = await client.PutAsJsonAsync(path, new { discount_value = 150 });
        using var hugeBoth = await client.PutAsJsonAsync(path, new { discount_type = "percentage", discount_value = 150 });
        using var blank = await client.PutAsJsonAsync(path, new { code = string.Empty, discount_type = "other" });
        using var fixedAmount = await client.PutAsJsonAsync(path, new { discount_type = "fixed_amount", discount_value = 150, contact_id = (Guid?)null, notes = "Cleared", min_quantity = 2 });
        using var unknownContact = await client.PutAsJsonAsync(path, new { contact_id = Guid.NewGuid() });
        using var unknown = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { name = "None" });

        var inactive = await off.ReportDataAsync();
        Assert.Equal((false, "inactive"), (inactive.GetProperty("is_active").GetBoolean(), inactive.GetProperty("state").GetString()));
        var back = await renamed.ReportDataAsync();
        Assert.Equal(("Renamed", "active", "UPD-1"), (back.GetProperty("name").GetString(), back.GetProperty("state").GetString(), back.GetProperty("code").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
        (await backwards.ReadJsonAsync()).AssertErrors("ends_on");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, huge.StatusCode);
        (await huge.ReadJsonAsync()).AssertErrors("discount_value");
        (await hugeBoth.ReadJsonAsync()).AssertErrors("discount_value");
        (await blank.ReadJsonAsync()).AssertErrors("code", "discount_type");
        var changed = await fixedAmount.ReportDataAsync();
        Assert.Equal(("fixed_amount", 150m, 2m, "Cleared", JsonValueKind.Null), (changed.GetProperty("discount_type").GetString(), changed.Money("discount_value"), changed.Money("min_quantity"), changed.GetProperty("notes").GetString(), changed.GetProperty("contact_id").ValueKind));
        (await unknownContact.ReadJsonAsync()).AssertErrors("contact_id");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Created, other.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesThePromotion_AndItsCodeCanBeUsedAgain()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPromoDelete");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync(Root, Body("DEL-1", "percentage", 10));
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();

        using var deleted = await client.DeleteAsync($"{Root}/{id}");
        using var shown = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAsync($"{Root}/{id}");
        using var reused = await client.PostAsJsonAsync(Root, Body("DEL-1", "percentage", 10));

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task List_FiltersByStateOnADay_ByProductAndCustomer_AndTheDashboardCountsTheStates()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPromoList");
        var customer = await factory.AddContactAsync(world.Tenant, "List Customer");
        var product = await factory.AddProductAsync(world.Tenant, "LIST-SKU");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var active = await client.PostAsJsonAsync(Root, new { code = "L-ACT", name = "Active", discount_type = "percentage", discount_value = 5, product_id = product, starts_on = Today.AddDays(-5).Day(), ends_on = Today.AddDays(5).Day() });
        using var scheduled = await client.PostAsJsonAsync(Root, new { code = "L-SCH", name = "Scheduled", discount_type = "fixed_amount", discount_value = 2, contact_id = customer, starts_on = Today.AddDays(10).Day(), ends_on = Today.AddDays(20).Day() });
        using var expired = await client.PostAsJsonAsync(Root, Window("L-EXP", Today.AddDays(-30), Today.AddDays(-10)));
        using var inactive = await client.PostAsJsonAsync(Root, new { code = "L-OFF", name = "Off", discount_type = "percentage", discount_value = 5, starts_on = Today.AddDays(-5).Day(), ends_on = Today.AddDays(5).Day(), is_active = false });

        using var all = await client.GetAtAsync(Root);
        using var activeOnly = await client.GetAtAsync($"{Root}?state=active");
        using var scheduledOnly = await client.GetAtAsync($"{Root}?state=scheduled");
        using var expiredOnly = await client.GetAtAsync($"{Root}?state=expired");
        using var inactiveOnly = await client.GetAtAsync($"{Root}?state=inactive");
        using var later = await client.GetAtAsync($"{Root}?state=active&on={Today.AddDays(15).Day()}");
        using var byProduct = await client.GetAtAsync($"{Root}?product_id={product}");
        using var byCustomer = await client.GetAtAsync($"{Root}?contact_id={customer}");
        using var values = await client.GetAtAsync($"{Root}?grid_values=code");
        using var dashboard = await client.GetAtAsync("/api/v1/rebates/dashboard");
        using var badState = await client.GetAtAsync($"{Root}?state=nope&on=today&product_id=x&contact_id=y");

        Assert.All(new[] { active, scheduled, expired, inactive }, r => Assert.Equal(HttpStatusCode.Created, r.StatusCode));
        Assert.Equal(["L-SCH", "L-ACT", "L-OFF", "L-EXP"], await CodesAsync(all));
        Assert.Equal(["L-ACT"], await CodesAsync(activeOnly));
        Assert.Equal(["L-SCH"], await CodesAsync(scheduledOnly));
        Assert.Equal(["L-EXP"], await CodesAsync(expiredOnly));
        Assert.Equal(["L-OFF"], await CodesAsync(inactiveOnly));
        Assert.Equal(["L-SCH"], await CodesAsync(later));
        Assert.Equal(["L-ACT"], await CodesAsync(byProduct));
        Assert.Equal(["L-SCH"], await CodesAsync(byCustomer));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        var counters = (await dashboard.ReportDataAsync()).GetProperty("promotions");
        Assert.Equal((1, 1, 1), (counters.GetProperty("active").GetInt32(), counters.GetProperty("scheduled").GetInt32(), counters.GetProperty("expired").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badState.StatusCode);
        (await badState.ReadJsonAsync()).AssertErrors("state", "on", "product_id", "contact_id");
    }

    [Fact]
    public async Task Promotions_AreReadableByMembers_ButWritingNeedsAccess_AndCompaniesAreIsolated()
    {
        var world = await factory.SeedInvoicingWorldAsync("RbPromoAccess");
        var other = await factory.SeedInvoicingWorldAsync("RbPromoOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "RbPromoDenied", TenantRoles.Member, "deny:rebates");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var created = await client.PostAsJsonAsync(Root, Body("ACC-1", "percentage", 10));
        var id = (await created.ReportDataAsync()).GetProperty("id").GetString();

        using var readerList = await reader.GetAtAsync(Root);
        using var readerShow = await reader.GetAtAsync($"{Root}/{id}");
        using var readerStore = await reader.PostAsJsonAsync(Root, Body("ACC-2", "percentage", 10));
        using var readerUpdate = await reader.PutAsJsonAsync($"{Root}/{id}", new { name = "No" });
        using var readerDelete = await reader.DeleteAsync($"{Root}/{id}");
        using var deniedList = await denied.GetAtAsync(Root);
        using var anonymousList = await anonymous.GetAtAsync(Root);
        using var foreignList = await foreign.GetAtAsync(Root);
        using var foreignShow = await foreign.GetAtAsync($"{Root}/{id}");
        using var foreignUpdate = await foreign.PutAsJsonAsync($"{Root}/{id}", new { name = "No" });
        using var foreignDelete = await foreign.DeleteAsync($"{Root}/{id}");
        using var foreignSame = await foreign.PostAsJsonAsync(Root, Body("ACC-1", "percentage", 10));

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Empty((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Created, foreignSame.StatusCode);
    }

    private static object Body(string code, string type, decimal value) =>
        new { code, name = "Promotion " + code, discount_type = type, discount_value = value, starts_on = Today.Day(), ends_on = Today.AddDays(30).Day() };

    private static object Window(string code, DateOnly from, DateOnly to) =>
        new { code, name = "Promotion " + code, discount_type = "percentage", discount_value = 1, starts_on = from.Day(), ends_on = to.Day() };

    private static async Task<string[]> CodesAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(p => p.GetProperty("code").GetString()!)];
}
