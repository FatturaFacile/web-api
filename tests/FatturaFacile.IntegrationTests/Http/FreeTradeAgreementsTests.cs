// <copyright file="FreeTradeAgreementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class FreeTradeAgreementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/free-trade-agreements";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var code = NewCode();

        using var created = await client.PostAsJsonAsync(Path, Valid(" " + code + " ", new
        {
            value_threshold_eur = "6000.50",
            value_threshold_chf = 6500,
            supports_approved_exporter = true,
            supports_rex = false,
            notes = " Some notes ",
            is_active = true,
        }));
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { partner_countries = new[] { "CH", "DE", "FR" }, value_threshold_chf = 7000 });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { is_active = false, notes = (string?)null, value_threshold_eur = (decimal?)null });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");
        var patchedData = (await patched.ReadJsonAsync()).GetProperty("data");
        var putData = (await put.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.True(createdBody.GetProperty("success").GetBoolean());
        Assert.Equal(code, data.GetProperty("code").GetString());
        Assert.Equal("Agreement", data.GetProperty("name").GetProperty("en").GetString());
        Assert.Equal(["CH", "IT"], data.GetProperty("partner_countries").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(6000.50m, data.GetProperty("value_threshold_eur").AsDecimal());
        Assert.Equal(6500m, data.GetProperty("value_threshold_chf").AsDecimal());
        Assert.Equal(["EUR.1", "Origin declaration"], data.GetProperty("proof_types").EnumerateArray().Select(c => c.GetString()));
        Assert.True(data.GetProperty("supports_approved_exporter").GetBoolean());
        Assert.False(data.GetProperty("supports_rex").GetBoolean());
        Assert.Equal("The goods are of preferential origin", data.GetProperty("declaration_templates").GetProperty("en").GetString());
        Assert.Equal("No authorization", data.GetProperty("declaration_templates_no_auth").GetProperty("en").GetString());
        Assert.Equal("Some notes", data.GetProperty("notes").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.False(data.TryGetProperty("tenant_id", out _));
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal(["CH", "DE", "FR"], patchedData.GetProperty("partner_countries").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal(7000m, patchedData.GetProperty("value_threshold_chf").AsDecimal());
        Assert.Equal(6000.50m, patchedData.GetProperty("value_threshold_eur").AsDecimal());
        Assert.False(putData.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, putData.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, putData.GetProperty("value_threshold_eur").ValueKind);
        Assert.Equal(7000m, putData.GetProperty("value_threshold_chf").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Create_WithoutOptionalFields_UsesTheDefaults()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var agreement = await client.CreateAsync(Path, Valid(NewCode(), new { }));

        Assert.False(agreement.GetProperty("supports_approved_exporter").GetBoolean());
        Assert.False(agreement.GetProperty("supports_rex").GetBoolean());
        Assert.True(agreement.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, agreement.GetProperty("value_threshold_eur").ValueKind);
        Assert.Equal(JsonValueKind.Null, agreement.GetProperty("value_threshold_chf").ValueKind);
        Assert.Equal(JsonValueKind.Null, agreement.GetProperty("notes").ValueKind);
    }

    [Fact]
    public async Task Update_ReplacesTheLocaleMapsAsAWhole()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var agreement = await client.CreateAsync(Path, Valid(NewCode(), new { }));

        using var patched = await client.PatchAsJsonAsync($"{Path}/{agreement.Id()}", new { name = new { it = "Accordo", de = (string?)null }, proof_types = new[] { "A.TR" } });
        var data = (await patched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(["it"], data.GetProperty("name").EnumerateObject().Select(p => p.Name));
        Assert.Equal("Accordo", data.GetProperty("name").GetProperty("it").GetString());
        Assert.Equal(["A.TR"], data.GetProperty("proof_types").EnumerateArray().Select(c => c.GetString()));
        Assert.Equal("The goods are of preferential origin", data.GetProperty("declaration_templates").GetProperty("en").GetString());
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var taken = NewCode();
        var existing = await client.CreateAsync(Path, Valid(taken, new { }));

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var duplicate = await client.PostAsJsonAsync(Path, Valid(taken, new { }));
        using var fewCountries = await client.PostAsJsonAsync(Path, new { code = NewCode(), name = new { en = "x" }, partner_countries = new[] { "CH" }, proof_types = new[] { "P" }, declaration_templates = new { en = "x" }, declaration_templates_no_auth = new { en = "x" } });
        using var badCountries = await client.PostAsJsonAsync(Path, new { code = NewCode(), name = new { en = "x" }, partner_countries = new[] { "ch", "ITA", "DE" }, proof_types = new[] { new string('p', FreeTradeAgreement.ProofTypeMaxLength + 1) }, declaration_templates = new { en = "x" }, declaration_templates_no_auth = new { en = "x" } });
        using var emptyLists = await client.PostAsJsonAsync(Path, new { code = NewCode(), name = new { }, partner_countries = Array.Empty<string>(), proof_types = Array.Empty<string>(), declaration_templates = new { }, declaration_templates_no_auth = new { } });
        using var negatives = await client.PostAsJsonAsync(Path, new { code = NewCode(), value_threshold_eur = -1, value_threshold_chf = "abc", supports_rex = "maybe", is_active = "perhaps" });
        using var longCode = await client.PostAsJsonAsync(Path, new { code = new string('c', FreeTradeAgreement.CodeMaxLength + 1) });
        using var clearedMap = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { name = new { }, partner_countries = (string?)null });
        using var sameOnSelf = await client.PatchAsJsonAsync($"{Path}/{existing.Id()}", new { code = taken });

        var missingBody = await missing.ReadJsonAsync();
        foreach (var field in new[] { "code", "name", "partner_countries", "proof_types", "declaration_templates", "declaration_templates_no_auth" })
        {
            Assert.True(missingBody.HasError(field), field);
        }

        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.True((await fewCountries.ReadJsonAsync()).HasError("partner_countries"));
        var countryBody = await badCountries.ReadJsonAsync();
        Assert.True(countryBody.HasError("partner_countries.0"));
        Assert.True(countryBody.HasError("partner_countries.1"));
        Assert.False(countryBody.HasError("partner_countries.2"));
        Assert.True(countryBody.HasError("proof_types.0"));
        var emptyBody = await emptyLists.ReadJsonAsync();
        foreach (var field in new[] { "name", "partner_countries", "proof_types", "declaration_templates", "declaration_templates_no_auth" })
        {
            Assert.True(emptyBody.HasError(field), field);
        }

        var negativeBody = await negatives.ReadJsonAsync();
        foreach (var field in new[] { "value_threshold_eur", "value_threshold_chf", "supports_rex", "is_active" })
        {
            Assert.True(negativeBody.HasError(field), field);
        }

        Assert.True((await longCode.ReadJsonAsync()).HasError("code"));
        var clearedBody = await clearedMap.ReadJsonAsync();
        Assert.True(clearedBody.HasError("name"));
        Assert.True(clearedBody.HasError("partner_countries"));
        foreach (var response in new[] { missing, duplicate, fewCountries, badCountries, emptyLists, negatives, longCode, clearedMap })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, sameOnSelf.StatusCode);
    }

    [Fact]
    public async Task TypeErrorsAndRuleErrors_AreMergedWithNestedKeys()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string body = /*lang=json,strict*/ """{ "code": 5, "name": { "it": 5, "en": "ok" }, "partner_countries": [ 1, "CH", "IT" ], "proof_types": [ "A", 2, { } ], "declaration_templates": "x", "declaration_templates_no_auth": [ ] }""";

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent(body, Encoding.UTF8, "application/json"));
        using var notAList = await client.PostAsJsonAsync(Path, new { code = NewCode(), partner_countries = "CH", proof_types = new { a = 1 } });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");
        var listErrors = (await notAList.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("The code field must be a string.", errors.GetProperty("code")[0].GetString());
        Assert.Equal("The name.it field must be a string.", errors.GetProperty("name.it")[0].GetString());
        Assert.False(errors.TryGetProperty("name", out _));
        Assert.Equal("The partner countries.0 field must be a string.", errors.GetProperty("partner_countries.0")[0].GetString());
        Assert.False(errors.TryGetProperty("partner_countries", out _));
        Assert.True(errors.TryGetProperty("proof_types.1", out _));
        Assert.True(errors.TryGetProperty("proof_types.2", out _));
        Assert.True(errors.TryGetProperty("declaration_templates", out _));
        Assert.True(errors.TryGetProperty("declaration_templates_no_auth", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAList.StatusCode);
        Assert.True(listErrors.TryGetProperty("partner_countries", out _));
        Assert.True(listErrors.TryGetProperty("proof_types", out _));
    }

    [Fact]
    public async Task Codes_AreUniqueAmongAllRowsAndReusableAfterADelete()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var code = NewCode();
        var first = await client.CreateAsync(Path, Valid(code, new { }));

        using var deleted = await client.DeleteAtAsync($"{Path}/{first.Id()}");
        using var recreated = await client.PostAsJsonAsync(Path, Valid(code, new { }));

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task Agreements_AreSharedAndWritableByEveryAuthenticatedUser()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        var foreignEmail = $"fta-foreign-{Guid.NewGuid():N}@api.test";
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, foreignEmail, activeTenantId: world.Foreign);
            await TestData.AddMembershipAsync(ctx, world.Foreign, user.Id, TenantRoles.Owner);
            return user.Id;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var created = await owner.CreateAsync(Path, Valid(NewCode(), new { }));

        using var foreignShow = await foreign.GetAtAsync($"{Path}/{created.Id()}");
        using var deniedShow = await denied.GetAtAsync($"{Path}/{created.Id()}");
        using var foreignUpdate = await foreign.PatchAsJsonAsync($"{Path}/{created.Id()}", new { notes = "Edited by another tenant" });
        using var foreignCreate = await foreign.PostAsJsonAsync(Path, Valid(NewCode(), new { }));
        using var deniedCreate = await denied.PostAsJsonAsync(Path, Valid(NewCode(), new { }));
        using var foreignDelete = await foreign.DeleteAtAsync($"{Path}/{created.Id()}");

        Assert.Equal(HttpStatusCode.OK, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.OK, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, foreignCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, foreignDelete.StatusCode);
    }

    [Fact]
    public async Task Authorization_RequiresAuthentication_AndReadOnlyRolesCannotWrite()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Path);
        using var readerRead = await reader.GetAtAsync(Path);
        using var readerWrite = await reader.PostAsJsonAsync(Path, Valid(NewCode(), new { }));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal("read_only_access", (await readerWrite.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task UnknownAgreements_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var missing = $"{Path}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(missing);
        using var update = await client.PatchAsJsonAsync(missing, new { is_active = false });
        using var delete = await client.DeleteAtAsync(missing);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheAgreementsByCode_WithFiltersSortAndPagination()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var token = "ZZ" + Guid.NewGuid().ToString("N")[..8];
        await client.CreateAsync(Path, Valid(token + "-C", new { supports_rex = true, supports_approved_exporter = true, notes = "gamma note" }));
        await client.CreateAsync(Path, Valid(token + "-A", new { supports_rex = true, notes = "alpha note" }));
        await client.CreateAsync(Path, Valid(token + "-D", new { }));
        await client.CreateAsync(Path, Valid(token + "-B", new { is_active = false, supports_approved_exporter = true, notes = "beta note" }));
        string[] all = [token + "-A", token + "-B", token + "-C", token + "-D"];

        var plain = await Codes(client, $"filter_like[code]={token}");
        var descending = await Codes(client, $"filter_like[code]={token}&sort_by=code&sort_dir=desc");
        var active = await Codes(client, $"filter_like[code]={token}&is_active=yes");
        var inactive = await Codes(client, $"filter_like[code]={token}&is_active=0");
        var rex = await Codes(client, $"filter_like[code]={token}&filter[supports_rex][]=1");
        var approved = await Codes(client, $"filter_like[code]={token}&filter[supports_approved_exporter][]=true");
        var notes = await Codes(client, $"filter_like[code]={token}&filter_like[notes]=ALPHA");
        var exact = await Codes(client, $"filter[code][]={token}-D");
        var meta = (await Raw(client, $"filter_like[code]={token}")).GetProperty("meta");

        Assert.Equal(all, plain);
        Assert.Equal(all.OrderDescending(StringComparer.Ordinal), descending);
        Assert.Equal([all[0], all[2], all[3]], active);
        Assert.Equal([all[1]], inactive);
        Assert.Equal([all[0], all[2]], rex);
        Assert.Equal([all[1], all[2]], approved);
        Assert.Equal([all[0]], notes);
        Assert.Equal([all[3]], exact);
        Assert.Equal(15, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(4, meta.GetProperty("total").GetInt32());
        Assert.Equal(1, meta.GetProperty("last_page").GetInt32());
        Assert.Equal(1, meta.GetProperty("current_page").GetInt32());
    }

    [Fact]
    public async Task Index_PaginatesClampsAndReturnsGridValues()
    {
        var world = await factory.SeedCatalogWorldAsync("Fta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var token = "YY" + Guid.NewGuid().ToString("N")[..8];
        foreach (var suffix in new[] { "-1", "-2", "-3", "-4", "-5" })
        {
            await client.CreateAsync(Path, Valid(token + suffix, new { supports_rex = string.Equals(suffix, "-1", StringComparison.Ordinal) || string.Equals(suffix, "-2", StringComparison.Ordinal) }));
        }

        var first = await Raw(client, $"filter_like[code]={token}&per_page=2");
        var last = await Raw(client, $"filter_like[code]={token}&per_page=2&page=3");
        var beyond = await Raw(client, $"filter_like[code]={token}&per_page=2&page=9");
        var clamped = await Raw(client, $"filter_like[code]={token}&per_page=1000");
        var fallback = await Raw(client, $"filter_like[code]={token}&per_page=-4&page=-1");
        var values = await Raw(client, $"filter_like[code]={token}&grid_values=supports_rex&grid_scope=filtered");
        var unfilteredValues = await Raw(client, $"grid_values=supports_rex&filter_like[code]={token}");

        Assert.Equal([token + "-1", token + "-2"], first.Strings("code"));
        Assert.Equal(3, first.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(5, first.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal([token + "-5"], last.Strings("code"));
        Assert.Equal(5, last.GetProperty("meta").GetProperty("from").GetInt32());
        Assert.Empty(beyond.Strings("code"));
        Assert.Equal(200, clamped.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(15, fallback.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(1, fallback.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Equal("supports_rex", values.GetProperty("meta").GetProperty("column").GetString());
        var counts = values.GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);
        Assert.Equal(2, counts["1"]);
        Assert.Equal(3, counts["0"]);
        Assert.Equal(2, unfilteredValues.GetProperty("data").GetArrayLength());
    }

    private static object Valid(string code, object extra)
    {
        var fields = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["code"] = JsonSerializer.SerializeToElement(code),
            ["name"] = JsonSerializer.SerializeToElement(new { en = "Agreement" }),
            ["partner_countries"] = JsonSerializer.SerializeToElement(new[] { "CH", "IT" }),
            ["proof_types"] = JsonSerializer.SerializeToElement(new[] { "EUR.1", "Origin declaration" }),
            ["declaration_templates"] = JsonSerializer.SerializeToElement(new { en = "The goods are of preferential origin" }),
            ["declaration_templates_no_auth"] = JsonSerializer.SerializeToElement(new { en = "No authorization" }),
        };
        foreach (var property in JsonSerializer.SerializeToElement(extra).EnumerateObject())
        {
            fields[property.Name] = property.Value.Clone();
        }

        return fields;
    }

    private static string NewCode() => "FTA-" + Guid.NewGuid().ToString("N")[..12];

    private static async Task<string[]> Codes(HttpClient client, string query) => (await Raw(client, query)).Strings("code");

    private static async Task<JsonElement> Raw(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Path}?{query}");
        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return body.Clone();
    }
}
