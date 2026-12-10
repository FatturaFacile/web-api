// <copyright file="QuoteCpqReadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class QuoteCpqReadTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Quotes = CpqTestSupport.Quotes;

    [Fact]
    public async Task Cpq_ReturnsTheQuoteWithCostsOnlyForTheRolesThatSeeThem()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqShow");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();

        using var full = await owner.GetAtAsync($"{Quotes}/{quote}/cpq");
        using var limited = await reader.GetAtAsync($"{Quotes}/{quote}/cpq");
        var ownerLine = (await full.ReadJsonAsync()).GetProperty("data").GetProperty("items")[0];
        var readerData = (await limited.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, full.StatusCode);
        Assert.Equal(30m, ownerLine.GetProperty("cost_price").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, limited.StatusCode);
        Assert.Equal(quote, readerData.Id());
        Assert.True(IsAbsentOrNull(readerData.GetProperty("items")[0], "cost_price"));
        Assert.True(IsAbsentOrNull(readerData.GetProperty("items")[0], "labor_cost"));
    }

    [Fact]
    public async Task Margin_ReportsCostNetPriceAndGrossMarginForTheRolesThatSeeCosts()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqMargin");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();

        using var response = await owner.GetAtAsync($"{Quotes}/{quote}/margin");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var totals = data.GetProperty("totals");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(100m, totals.GetProperty("net_total").AsDecimal());
        Assert.Equal(70m, totals.GetProperty("cost_total").AsDecimal());
        Assert.Equal(30m, totals.GetProperty("margin_amount").AsDecimal());
        Assert.Equal(30m, totals.GetProperty("margin_percent").AsDecimal());
    }

    [Fact]
    public async Task Margin_IsRefusedToRolesWithoutCostVisibilityAndUnknownOrForeignQuotesAreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqMarginGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqMarginOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var path = $"{Quotes}/{quote}/margin";

        using var plain = await reader.GetAtAsync(path);
        using var blocked = await denied.GetAtAsync(path);
        using var foreign = await intruder.GetAtAsync(path);
        using var unknown = await owner.GetAtAsync($"{Quotes}/{Guid.CreateVersion7()}/margin");
        using var unauthenticated = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, plain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Simulate_ReturnsTheCurrentAndTheSimulatedFigures()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSimulate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var path = $"{Quotes}/{quote}/simulate";

        using var discount = await owner.PostAsJsonAsync(path, new { mode = "discount_percent", value = 10 });
        using var margin = await owner.PostAsJsonAsync(path, new { mode = "target_margin_percent", value = 20, setup_cost = 0, surcharge_amount = 0, cost_exchange_rate = 1 });
        using var price = await owner.PostAsJsonAsync(path, new { mode = "target_total_price", value = 80 });
        var discounted = (await discount.ReadJsonAsync()).GetProperty("data");
        var targeted = (await margin.ReadJsonAsync()).GetProperty("data");
        var priced = (await price.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, discount.StatusCode);
        Assert.Equal(100m, discounted.GetProperty("current").GetProperty("net_total").AsDecimal());
        Assert.Equal(90m, discounted.GetProperty("simulated").GetProperty("net_total").AsDecimal());
        Assert.Equal(10m, discounted.GetProperty("global_discount_percent").AsDecimal());
        Assert.True(discounted.GetProperty("achievable").GetBoolean());
        Assert.Equal("discount_percent", discounted.GetProperty("mode").GetString());
        Assert.Equal(HttpStatusCode.OK, margin.StatusCode);
        Assert.Equal(20m, targeted.GetProperty("simulated").GetProperty("margin_percent").AsDecimal());
        Assert.Equal(20m, priced.GetProperty("global_discount_percent").AsDecimal());
        Assert.Equal(80m, priced.GetProperty("simulated").GetProperty("net_total").AsDecimal());
    }

    [Fact]
    public async Task Simulate_ReportsEveryInvalidField()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSimulateInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{Quotes}/{(await owner.CreateQuoteAsync(contact)).Id()}/simulate";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var badMode = await owner.PostAsJsonAsync(path, new { mode = "bogus", value = 1 });
        using var typed = await owner.PostAsJsonAsync(path, new { mode = 5, value = "abc", surcharge_amount = "x", setup_cost = "y", cost_exchange_rate = "z" });
        using var tooHigh = await owner.PostAsJsonAsync(path, new { mode = "discount_percent", value = 101 });
        using var negatives = await owner.PostAsJsonAsync(path, new { mode = "discount_percent", value = -1, surcharge_amount = -1, setup_cost = -1, cost_exchange_rate = 0 });

        foreach (var response in new[] { empty, badMode, typed, tooHigh, negatives })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        var typedBody = await typed.ReadJsonAsync();
        var negativeBody = await negatives.ReadJsonAsync();
        Assert.True(emptyBody.HasError("mode"));
        Assert.True(emptyBody.HasError("value"));
        Assert.True((await badMode.ReadJsonAsync()).HasError("mode"));
        Assert.True(typedBody.HasError("mode"));
        Assert.True(typedBody.HasError("value"));
        Assert.True(typedBody.HasError("surcharge_amount"));
        Assert.True(typedBody.HasError("setup_cost"));
        Assert.True(typedBody.HasError("cost_exchange_rate"));
        Assert.True((await tooHigh.ReadJsonAsync()).HasError("value"));
        Assert.True(negativeBody.HasError("value"));
        Assert.True(negativeBody.HasError("surcharge_amount"));
        Assert.True(negativeBody.HasError("setup_cost"));
        Assert.True(negativeBody.HasError("cost_exchange_rate"));
    }

    [Fact]
    public async Task Simulate_IsGuardedByRoleModuleAndTenantAndIsIdempotent()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSimulateGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqSimulateOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var path = $"{Quotes}/{quote}/simulate";
        var body = new { mode = "discount_percent", value = 5 };
        var key = "sim-" + Guid.NewGuid().ToString("N");

        using var unauthenticated = await anonymous.PostAsJsonAsync(path, body);
        using var readOnly = await reader.PostAsJsonAsync(path, body);
        using var foreign = await intruder.PostAsJsonAsync(path, body);
        using var unknown = await owner.PostAsJsonAsync($"{Quotes}/{Guid.CreateVersion7()}/simulate", body);
        using var first = await owner.PostIdempotentAsync(path, body, key);
        using var replay = await owner.PostIdempotentAsync(path, body, key);

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Simulate_IsRefusedToAWriterWithoutCostVisibility()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqSimulateMember");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var (_, email) = await factory.AddMemberAsync(world.Tenant, "plain", FatturaFacile.Domain.Platform.TenantRoles.Member, "invoicing.read", "invoicing.write");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var plain = await factory.CreateBearerClientAsync(email);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();

        using var simulate = await plain.PostAsJsonAsync($"{Quotes}/{quote}/simulate", new { mode = "discount_percent", value = 5 });
        using var margin = await plain.GetAtAsync($"{Quotes}/{quote}/margin");

        Assert.Equal(HttpStatusCode.Forbidden, simulate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, margin.StatusCode);
    }

    [Fact]
    public async Task Revisions_ListTheWholeHistoryOldestFirstFromAnyRevision()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqRevisions");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await owner.CreateQuoteAsync(contact)).Id();
        using var revised = await owner.PostAsJsonAsync($"{Quotes}/{first}/revise", new { revision_notes = "Round two" });
        var second = (await revised.ReadJsonAsync()).GetProperty("data").Id();

        using var fromFirst = await owner.GetAtAsync($"{Quotes}/{first}/revisions");
        using var fromSecond = await owner.GetAtAsync($"{Quotes}/{second}/revisions");
        var rows = (await fromFirst.ReadJsonAsync()).GetProperty("data");
        var again = (await fromSecond.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, fromFirst.StatusCode);
        Assert.Equal(2, rows.GetArrayLength());
        Assert.Equal([first, second], rows.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([1, 2], rows.EnumerateArray().Select(r => r.GetProperty("revision_number").GetInt32()));
        Assert.Equal(["superseded", "draft"], rows.EnumerateArray().Select(r => r.GetProperty("status").GetString()));
        Assert.Equal([false, true], rows.EnumerateArray().Select(r => r.GetProperty("is_current_revision").GetBoolean()));
        Assert.Equal("Round two", rows[1].GetProperty("revision_notes").GetString());
        Assert.Equal(100m, rows[1].GetProperty("total_net").AsDecimal());
        Assert.Equal(rows.EnumerateArray().Select(r => r.Id()), again.EnumerateArray().Select(r => r.Id()));
    }

    [Fact]
    public async Task Revisions_AreGuardedByModuleAndTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqRevisionsGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqRevisionsOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = $"{Quotes}/{(await owner.CreateQuoteAsync(contact)).Id()}/revisions";

        using var allowed = await reader.GetAtAsync(path);
        using var blocked = await denied.GetAtAsync(path);
        using var foreign = await intruder.GetAtAsync(path);
        using var unknown = await owner.GetAtAsync($"{Quotes}/{Guid.CreateVersion7()}/revisions");
        using var unauthenticated = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Diff_ComparesTwoRevisionsAndHidesCostsFromOtherRoles()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqDiff");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var first = (await owner.CreateQuoteAsync(contact)).Id();
        using var revised = await owner.PostAsJsonAsync($"{Quotes}/{first}/revise", new { items = new[] { Line("Widget", 3m, 35m), Line("Extra", 1m) } });
        var second = (await revised.ReadJsonAsync()).GetProperty("data").Id();

        using var full = await owner.GetAtAsync($"{Quotes}/{first}/diff/{second}");
        using var limited = await reader.GetAtAsync($"{Quotes}/{first}/diff/{second}");
        var data = (await full.ReadJsonAsync()).GetProperty("data");
        var hidden = (await limited.ReadJsonAsync()).GetProperty("data");
        var modified = Assert.Single(data.GetProperty("items").GetProperty("modified").EnumerateArray());
        var added = Assert.Single(data.GetProperty("items").GetProperty("added").EnumerateArray());

        Assert.Equal(HttpStatusCode.OK, full.StatusCode);
        Assert.Equal((first, second, 2), (data.GetProperty("from").Id(), data.GetProperty("to").Id(), data.GetProperty("to").GetProperty("revision_number").GetInt32()));
        Assert.Equal("Widget", modified.GetProperty("description").GetString());
        Assert.Equal(2m, modified.GetProperty("changes").GetProperty("quantity").GetProperty("from").AsDecimal());
        Assert.Equal(3m, modified.GetProperty("changes").GetProperty("quantity").GetProperty("to").AsDecimal());
        Assert.Equal("Extra", added.GetProperty("description").GetString());
        Assert.Empty(data.GetProperty("items").GetProperty("removed").EnumerateArray());
        Assert.Equal(100m, data.GetProperty("totals").GetProperty("total_net").GetProperty("from").AsDecimal());
        Assert.Equal(200m, data.GetProperty("totals").GetProperty("total_net").GetProperty("to").AsDecimal());
        Assert.Equal(100m, data.GetProperty("totals").GetProperty("total_net").GetProperty("delta").AsDecimal());
        Assert.True(data.GetProperty("totals").TryGetProperty("cost_total", out _));
        Assert.Equal(35m, modified.GetProperty("changes").GetProperty("cost_price").GetProperty("to").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, limited.StatusCode);
        Assert.False(hidden.GetProperty("totals").TryGetProperty("cost_total", out _));
        Assert.False(hidden.GetProperty("totals").TryGetProperty("margin_percent", out _));
        Assert.True(hidden.GetProperty("totals").TryGetProperty("total_net", out _));
        Assert.False(Assert.Single(hidden.GetProperty("items").GetProperty("modified").EnumerateArray()).GetProperty("changes").TryGetProperty("cost_price", out _));
    }

    [Fact]
    public async Task Diff_RefusesQuotesThatAreNotRevisionsOfEachOther()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqDiffInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var one = (await owner.CreateQuoteAsync(contact)).Id();
        var two = (await owner.CreateQuoteAsync(contact)).Id();

        using var unrelated = await owner.GetAtAsync($"{Quotes}/{one}/diff/{two}");
        using var unknownOther = await owner.GetAtAsync($"{Quotes}/{one}/diff/{Guid.CreateVersion7()}");
        using var unknownFirst = await owner.GetAtAsync($"{Quotes}/{Guid.CreateVersion7()}/diff/{two}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unrelated.StatusCode);
        Assert.True((await unrelated.ReadJsonAsync()).HasError("quote"));
        Assert.Equal(HttpStatusCode.NotFound, unknownOther.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownFirst.StatusCode);
    }

    [Fact]
    public async Task Diff_IsGuardedByModuleAndTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqDiffGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqDiffOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var first = (await owner.CreateQuoteAsync(contact)).Id();
        using var revised = await owner.PostAsJsonAsync($"{Quotes}/{first}/revise", new { });
        var path = $"{Quotes}/{first}/diff/{(await revised.ReadJsonAsync()).GetProperty("data").Id()}";

        using var blocked = await denied.GetAtAsync(path);
        using var foreign = await intruder.GetAtAsync(path);
        using var unauthenticated = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task PreviewPdf_RendersTheQuoteInlineInTheChosenLanguage()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqPdf");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var quote = (await owner.CreateQuoteAsync(contact)).Id();
        var path = $"{Quotes}/{quote}/preview-pdf";

        using var english = await owner.GetAtAsync(path + "?locale=en");
        using var german = await owner.GetAtAsync(path + "?locale=de&show_technical_details=false");
        using var numeric = await reader.GetAtAsync(path + "?locale=fr&show_technical_details=1");
        using var zero = await owner.GetAtAsync(path + "?locale=it&show_technical_details=0");
        var bytes = await english.Content.ReadAsByteArrayAsync();

        Assert.Equal(HttpStatusCode.OK, english.StatusCode);
        Assert.Equal("application/pdf", english.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", english.Content.Headers.ContentDisposition?.DispositionType);
        Assert.StartsWith("quote-", english.Content.Headers.ContentDisposition?.FileName?.Trim('"'), StringComparison.Ordinal);
        Assert.StartsWith("%PDF", Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, german.StatusCode);
        Assert.Equal(HttpStatusCode.OK, numeric.StatusCode);
        Assert.Equal(HttpStatusCode.OK, zero.StatusCode);
    }

    [Fact]
    public async Task PreviewPdf_ValidatesTheQueryAndIsGuardedByModuleAndTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqPdfGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqPdfOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = $"{Quotes}/{(await owner.CreateQuoteAsync(contact)).Id()}/preview-pdf";

        using var missing = await owner.GetAtAsync(path);
        using var unsupported = await owner.GetAtAsync(path + "?locale=es");
        using var notBoolean = await owner.GetAtAsync(path + "?locale=en&show_technical_details=maybe");
        using var blocked = await denied.GetAtAsync(path + "?locale=en");
        using var foreign = await intruder.GetAtAsync(path + "?locale=en");
        using var unknown = await owner.GetAtAsync($"{Quotes}/{Guid.CreateVersion7()}/preview-pdf?locale=en");
        using var unauthenticated = await anonymous.GetAtAsync(path + "?locale=en");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("locale"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.True((await unsupported.ReadJsonAsync()).HasError("locale"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notBoolean.StatusCode);
        Assert.True((await notBoolean.ReadJsonAsync()).HasError("show_technical_details"));
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Cpq_IsGuardedByModuleAndTenant()
    {
        var world = await factory.SeedCatalogWorldAsync("CpqShowGuard");
        var other = await factory.SeedCatalogWorldAsync("CpqShowOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = $"{Quotes}/{(await owner.CreateQuoteAsync(contact)).Id()}/cpq";

        using var blocked = await denied.GetAtAsync(path);
        using var foreign = await intruder.GetAtAsync(path);
        using var unknown = await owner.GetAtAsync($"{Quotes}/{Guid.CreateVersion7()}/cpq");
        using var unauthenticated = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private static bool IsAbsentOrNull(JsonElement parent, string name) =>
        !parent.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null;

    private static object Line(string description, decimal quantity, decimal cost = 30m) =>
        new { description, quantity, unit_price = 50m, tax_rate = 22m, cost_price = cost, labor_cost = 5m };
}
