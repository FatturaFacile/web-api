// <copyright file="FiscalEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class FiscalEngineTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/fiscal-engine";
    private const string Rules = Root + "/rules";

    [Fact]
    public async Task EveryEndpoint_RequiresAuthentication()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { "/countries", "/xml-schemas", "/rules", $"/rules/{id}", "/IT/vat-rates", "/IT/stamp-duty", "/IT/withholding" })
        {
            using var response = await client.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        using var preflight = await client.PostAsJsonAsync(Root + "/xml-preflight", new { xml = "<a/>" });
        using var store = await client.PostAsJsonAsync(Rules, new { });
        using var update = await client.PutAsJsonAsync($"{Rules}/{id}", new { });
        using var delete = await client.DeleteAtAsync($"{Rules}/{id}");

        Assert.All([preflight, store, update, delete], r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(Rules, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Fact]
    public async Task Engines_AnswerByCountryAndSupplyDate()
    {
        var world = await factory.SeedInvoicingWorldAsync("FiscalEngines");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var countries = await client.GetAtAsync(Root + "/countries");
        using var swiss = await client.GetAtAsync(Root + "/ch/vat-rates?on=2020-06-01");
        using var atThreshold = await client.GetAtAsync(Root + "/IT/stamp-duty?amount=77.47&on=2026-01-01");
        using var above = await client.GetAtAsync(Root + "/IT/stamp-duty?amount=77.48&on=2026-01-01");
        using var withholding = await client.GetAtAsync(Root + "/IT/withholding?amount=1000.025&on=2026-01-01");

        Assert.Equal(["CH", "IT"], (await countries.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal("7.70", (await swiss.ReadJsonAsync()).GetProperty("data").GetProperty("rates").GetProperty("standard").GetString());
        Assert.False((await atThreshold.ReadJsonAsync()).GetProperty("data").GetProperty("due").GetBoolean());
        Assert.Equal("2.00", (await above.ReadJsonAsync()).GetProperty("data").GetProperty("amount").GetString());
        Assert.Equal("200.01", (await withholding.ReadJsonAsync()).GetProperty("data").GetProperty("withheld").GetString());
    }

    [Theory]
    [InlineData("/DE/vat-rates")]
    [InlineData("/IT/vat-rates?on=01.01.2026")]
    [InlineData("/IT/stamp-duty?amount=-1")]
    [InlineData("/IT/withholding?code=unknown")]
    [InlineData("/rules?per_page=101")]
    public async Task InvalidQueries_AreRejectedWith422(string path)
    {
        var world = await factory.SeedInvoicingWorldAsync("FiscalInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root + path);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Preflight_ListsTheSchemasAndChecksDocuments()
    {
        var world = await factory.SeedInvoicingWorldAsync("FiscalXml");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var schemas = await client.GetAtAsync(Root + "/xml-schemas");
        using var checkedFile = await client.PostAsJsonAsync(Root + "/xml-preflight", new { xml = "<a/>", schema = "pain.008" });
        using var undetected = await client.PostAsJsonAsync(Root + "/xml-preflight", new { xml = "<a/>" });
        using var unknown = await client.PostAsJsonAsync(Root + "/xml-preflight", new { xml = "<a/>", schema = "zzz" });
        using var empty = await client.PostAsJsonAsync(Root + "/xml-preflight", new { });

        Assert.Equal(9, (await schemas.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, checkedFile.StatusCode);
        Assert.False((await checkedFile.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.All([undetected, unknown, empty], r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
    }

    [Fact]
    public async Task Rules_CanBeManagedByTheirCompanyOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("FiscalRules");
        var other = await factory.SeedInvoicingWorldAsync("FiscalRulesOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { country = "it", rule_type = "stamp_duty", code = "invoice_amount", value_decimal = 3m, valid_from = "2026-01-01" };

        using var forbidden = await reader.PostAsJsonAsync(Rules, body);
        using var created = await client.PostIdempotentAsync(Rules, body, "fiscal-rule");
        using var replayed = await client.PostIdempotentAsync(Rules, body, "fiscal-rule");
        using var overlap = await client.PostAsJsonAsync(Rules, body);
        using var invalid = await client.PostAsJsonAsync(Rules, new { });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var listed = await client.GetAtAsync(Rules + "?country=IT&rule_type=stamp_duty&code=invoice_amount&on=2026-06-01");
        using var foreignList = await stranger.GetAtAsync(Rules + "?country=IT&rule_type=stamp_duty&code=invoice_amount&on=2026-06-01");
        using var foreignShow = await stranger.GetAtAsync($"{Rules}/{id}");
        using var foreignUpdate = await stranger.PutAsJsonAsync($"{Rules}/{id}", new { notes = "x" });
        using var updated = await client.PutAsJsonAsync($"{Rules}/{id}", new { value_decimal = 4m, valid_to = "2026-12-31" });
        using var badPeriod = await client.PutAsJsonAsync($"{Rules}/{id}", new { valid_to = "2025-01-01" });
        using var engine = await client.GetAtAsync(Root + "/IT/stamp-duty?amount=100&on=2026-06-01");
        using var foreignEngine = await stranger.GetAtAsync(Root + "/IT/stamp-duty?amount=100&on=2026-06-01");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(id, (await replayed.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, (await foreignList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal("4.000000", (await updated.ReadJsonAsync()).GetProperty("data").GetProperty("value_decimal").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal("4.00", (await engine.ReadJsonAsync()).GetProperty("data").GetProperty("amount").GetString());
        Assert.Equal("2.00", (await foreignEngine.ReadJsonAsync()).GetProperty("data").GetProperty("amount").GetString());

        using var deleteForbidden = await reader.DeleteAtAsync($"{Rules}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Rules}/{id}");
        using var gone = await client.GetAtAsync($"{Rules}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, deleteForbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task StatutoryRules_AreSeededAndReadOnly()
    {
        var world = await factory.SeedInvoicingWorldAsync("FiscalGlobal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var listed = await client.GetAtAsync(Rules + "?country=CH&rule_type=vat_box&code=standard&on=2026-01-01");
        var rule = (await listed.ReadJsonAsync()).GetProperty("data")[0];
        using var shown = await client.GetAtAsync($"{Rules}/{rule.Id()}");
        using var update = await client.PutAsJsonAsync($"{Rules}/{rule.Id()}", new { notes = "x" });
        using var delete = await client.DeleteAtAsync($"{Rules}/{rule.Id()}");

        Assert.Equal(("global", "303"), (rule.GetProperty("scope").GetString(), rule.GetProperty("value").GetProperty("box").GetString()));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }
}
