// <copyright file="CustomsTaricCodesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CustomsTaricCodesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/customs-taric-codes";

    private static int _sequence = 1000;

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var code = NextCode(6);

        using var created = await client.PostAsJsonAsync(Path, new
        {
            code = $" {code} ",
            description = new { it = "Convertitori", en = "Converters", de = (string?)null },
            supplementary_unit = "kg",
            duty_rate_notes = " notes ",
            is_active = true,
            valid_from = "2026-01-01",
            valid_to = "2026-12-31",
            duty_rate_percent = 2.5,
            duty_specific_amount = 10,
            duty_specific_currency = "EUR",
            duty_specific_unit = "100 kg",
            measures = new[]
            {
                new { type = "Third country duty", geographical_area = "1011", rate_percent = 2.5, valid_from = "2026-01-01", valid_to = "2026-12-31", legal_base = "Reg 2658/87" },
            },
        });
        var createdBody = await created.ReadJsonAsync();
        var data = createdBody.GetProperty("data");
        var id = data.Id();
        var measure = data.GetProperty("measures")[0];
        using var fetched = await client.GetAtAsync($"{Path}/{id}");
        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { description = new { en = "Power converters" }, duty_rate_percent = (decimal?)null, measures = Array.Empty<object>() });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { is_active = false });
        using var deleted = await client.DeleteAtAsync($"{Path}/{id}");
        using var gone = await client.GetAtAsync($"{Path}/{id}");
        var patchedData = (await patched.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.True(createdBody.GetProperty("success").GetBoolean());
        Assert.Equal(code, data.GetProperty("code").GetString());
        Assert.Equal("HS6", data.GetProperty("level").GetString());
        Assert.Equal("85", data.GetProperty("chapter").GetString());
        Assert.Equal("Convertitori", data.GetProperty("description").GetProperty("it").GetString());
        Assert.False(data.GetProperty("description").TryGetProperty("de", out _));
        Assert.Equal("kg", data.GetProperty("supplementary_unit").GetString());
        Assert.Equal("notes", data.GetProperty("duty_rate_notes").GetString());
        Assert.True(data.GetProperty("is_active").GetBoolean());
        Assert.Equal("2026-01-01", data.GetProperty("valid_from").GetString());
        Assert.Equal("2026-12-31", data.GetProperty("valid_to").GetString());
        Assert.Equal("2.5000", data.GetProperty("duty_rate_percent").GetString());
        Assert.Equal("10.0000", data.GetProperty("duty_specific_amount").GetString());
        Assert.Equal("EUR", data.GetProperty("duty_specific_currency").GetString());
        Assert.Equal("100 kg", data.GetProperty("duty_specific_unit").GetString());
        Assert.False(data.TryGetProperty("tenant_id", out _));
        Assert.Equal("Third country duty", measure.GetProperty("type").GetString());
        Assert.Equal("1011", measure.GetProperty("geographical_area").GetString());
        Assert.Equal(2.5m, measure.GetProperty("rate_percent").AsDecimal());
        Assert.Equal("2026-12-31", measure.GetProperty("valid_to").GetString());
        Assert.Equal("Reg 2658/87", measure.GetProperty("legal_base").GetString());
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal(1, (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("measures").GetArrayLength());
        Assert.Equal(["en"], patchedData.GetProperty("description").EnumerateObject().Select(p => p.Name));
        Assert.Equal(JsonValueKind.Null, patchedData.GetProperty("duty_rate_percent").ValueKind);
        Assert.Equal(0, patchedData.GetProperty("measures").GetArrayLength());
        Assert.Equal("EUR", patchedData.GetProperty("duty_specific_currency").GetString());
        Assert.False((await put.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Theory]
    [InlineData(6, "HS6")]
    [InlineData(8, "CN8")]
    [InlineData(10, "TARIC10")]
    public async Task Create_DerivesTheLevelAndChapterFromTheCode(int length, string level)
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var created = await client.CreateAsync(Path, new { code = NextCode(length), description = new { en = "Derived" } });

        Assert.Equal(level, created.GetProperty("level").GetString());
        Assert.Equal("85", created.GetProperty("chapter").GetString());
        Assert.True(created.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, created.GetProperty("source").ValueKind);
        Assert.Equal(0, created.GetProperty("measures").GetArrayLength());
    }

    [Fact]
    public async Task Update_RecodesTheLevelAndAllowsOverridingIt()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Path, new { code = NextCode(6), description = new { en = "Recode" } });
        var newCode = "72" + NextCode(6)[2..] + "11";

        using var recoded = await client.PatchAsJsonAsync($"{Path}/{created.Id()}", new { code = newCode });
        using var overridden = await client.PatchAsJsonAsync($"{Path}/{created.Id()}", new { level = "TARIC10", chapter = "99" });
        var recodedData = (await recoded.ReadJsonAsync()).GetProperty("data");
        var overriddenData = (await overridden.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(newCode, recodedData.GetProperty("code").GetString());
        Assert.Equal("CN8", recodedData.GetProperty("level").GetString());
        Assert.Equal("72", recodedData.GetProperty("chapter").GetString());
        Assert.Equal("TARIC10", overriddenData.GetProperty("level").GetString());
        Assert.Equal("99", overriddenData.GetProperty("chapter").GetString());
    }

    [Fact]
    public async Task PartialUpdates_KeepTheBusinessRulesOfTheStoredRow()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(Path, new
        {
            code = NextCode(6),
            description = new { en = "Rules" },
            valid_from = "2026-01-01",
            valid_to = "2026-12-31",
            duty_specific_amount = 5,
            duty_specific_currency = "CHF",
        });
        var url = $"{Path}/{created.Id()}";

        using var endAlone = await client.PatchAsJsonAsync(url, new { valid_to = "2026-06-30" });
        using var startAfterEnd = await client.PatchAsJsonAsync(url, new { valid_from = "2027-01-01" });
        using var amountWithoutCurrency = await client.PatchAsJsonAsync(url, new { duty_specific_amount = 7 });
        using var currencyCleared = await client.PatchAsJsonAsync(url, new { duty_specific_currency = (string?)null });
        using var amountAndCurrency = await client.PatchAsJsonAsync(url, new { duty_specific_amount = 7, duty_specific_currency = "EUR" });
        using var empty = await client.PatchAsJsonAsync(url, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, endAlone.StatusCode);
        Assert.True((await endAlone.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, startAfterEnd.StatusCode);
        Assert.Equal("taric_invalid_validity", (await startAfterEnd.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, amountWithoutCurrency.StatusCode);
        Assert.True((await amountWithoutCurrency.ReadJsonAsync()).HasError("duty_specific_currency"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, currencyCleared.StatusCode);
        Assert.Equal("taric_invalid_duty", (await currencyCleared.ReadJsonAsync()).GetProperty("code").GetString());
        var changed = (await amountAndCurrency.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("7.0000", changed.GetProperty("duty_specific_amount").GetString());
        Assert.Equal("EUR", changed.GetProperty("duty_specific_currency").GetString());
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblems()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var taken = NextCode(6);
        _ = await client.CreateAsync(Path, new { code = taken, description = new { en = "Taken" } });
        var description = new { en = "Ok" };

        using var missing = await client.PostAsJsonAsync(Path, new { });
        using var duplicate = await client.PostAsJsonAsync(Path, new { code = taken, description });
        using var wrongTypes = await client.PostAsJsonAsync(Path, new { code = 123456, description = new { en = 5 }, is_active = "maybe", valid_from = "01/02/2026", duty_rate_percent = "x" });
        using var emptyDescription = await client.PostAsJsonAsync(Path, new { code = NextCode(6), description = new { } });
        using var listDescription = await client.PostAsJsonAsync(Path, new { code = NextCode(6), description = new[] { "x" } });
        using var ranges = await client.PostAsJsonAsync(Path, new
        {
            code = NextCode(6),
            description,
            level = "X",
            chapter = "8",
            supplementary_unit = new string('u', CustomsTaricCode.SupplementaryUnitMaxLength + 1),
            duty_rate_percent = 1001,
            duty_specific_amount = -1,
            duty_specific_unit = new string('u', CustomsTaricCode.DutyUnitMaxLength + 1),
            valid_from = "2026-02-01",
            valid_to = "2026-01-01",
        });
        using var currency = await client.PostAsJsonAsync(Path, new { code = NextCode(6), description, duty_specific_amount = 5, duty_specific_currency = "EU" });
        using var amountOnly = await client.PostAsJsonAsync(Path, new { code = NextCode(6), description, duty_specific_amount = 5 });

        var missingBody = await missing.ReadJsonAsync();
        Assert.True(missingBody.HasError("code"));
        Assert.True(missingBody.HasError("description"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        foreach (var badCode in new[] { "12345", "12345678901", "abcdef", "1234 56" })
        {
            using var response = await client.PostAsJsonAsync(Path, new { code = badCode, description });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("code"), badCode);
        }

        var typeBody = await wrongTypes.ReadJsonAsync();
        foreach (var field in new[] { "code", "description.en", "is_active", "valid_from", "duty_rate_percent" })
        {
            Assert.True(typeBody.HasError(field), field);
        }

        Assert.Equal("The valid from field must match the format Y-m-d.", typeBody.GetProperty("errors").GetProperty("valid_from")[0].GetString());
        Assert.True((await emptyDescription.ReadJsonAsync()).HasError("description"));
        Assert.True((await listDescription.ReadJsonAsync()).HasError("description"));
        var rangeBody = await ranges.ReadJsonAsync();
        foreach (var field in new[] { "level", "chapter", "supplementary_unit", "duty_rate_percent", "duty_specific_amount", "duty_specific_unit", "valid_to" })
        {
            Assert.True(rangeBody.HasError(field), field);
        }

        Assert.True((await currency.ReadJsonAsync()).HasError("duty_specific_currency"));
        Assert.True((await amountOnly.ReadJsonAsync()).HasError("duty_specific_currency"));
        foreach (var response in new[] { missing, duplicate, wrongTypes, emptyDescription, listDescription, ranges, currency, amountOnly })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }
    }

    [Fact]
    public async Task InvalidMeasures_AreReportedWithNestedKeys()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = $$"""{ "code": "{{NextCode(6)}}", "description": { "en": "Measures" }, "measures": [ { }, { "type": 5 }, { "type": "{{new string('t', 61)}}", "geographical_area": "{{new string('g', 21)}}", "rate_percent": 1001, "legal_base": "{{new string('l', 121)}}" }, { "type": "ok", "rate_percent": -1, "valid_from": "2026/01/01", "valid_to": "nope" }, 7 ] }""";

        using var response = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent(body, Encoding.UTF8, "application/json"));
        using var notAnArray = await client.PostAsJsonAsync(Path, new { code = NextCode(6), description = new { en = "x" }, measures = "x" });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(errors.TryGetProperty("measures.0.type", out _));
        Assert.Equal("The measures.1.type field must be a string.", errors.GetProperty("measures.1.type")[0].GetString());
        foreach (var field in new[] { "type", "geographical_area", "rate_percent", "legal_base" })
        {
            Assert.True(errors.TryGetProperty($"measures.2.{field}", out _), field);
        }

        Assert.True(errors.TryGetProperty("measures.3.rate_percent", out _));
        Assert.Equal("The measures.3.valid from field must match the format Y-m-d.", errors.GetProperty("measures.3.valid_from")[0].GetString());
        Assert.True(errors.TryGetProperty("measures.3.valid_to", out _));
        Assert.True(errors.TryGetProperty("measures.4.type", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnArray.StatusCode);
        Assert.Equal("The measures field must be an array.", (await notAnArray.ReadJsonAsync()).GetProperty("errors").GetProperty("measures")[0].GetString());
    }

    [Fact]
    public async Task Codes_AreUniqueAmongAllRowsAndReusableAfterADelete()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var code = NextCode(8);
        var first = await client.CreateAsync(Path, new { code, description = new { en = "First" } });

        using var sameOnSelf = await client.PatchAsJsonAsync($"{Path}/{first.Id()}", new { code });
        using var deleted = await client.DeleteAtAsync($"{Path}/{first.Id()}");
        using var recreated = await client.PostAsJsonAsync(Path, new { code, description = new { en = "Second" } });

        Assert.Equal(HttpStatusCode.OK, sameOnSelf.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.Created, recreated.StatusCode);
    }

    [Fact]
    public async Task Codes_AreSharedAndWritableByEveryAuthenticatedUser()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var foreignEmail = $"taric-foreign-{suffix}@api.test";
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, foreignEmail, activeTenantId: world.Foreign);
            await TestData.AddMembershipAsync(ctx, world.Foreign, user.Id, TenantRoles.Owner);
            return user.Id;
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var created = await owner.CreateAsync(Path, new { code = NextCode(6), description = new { en = "Shared" } });

        using var foreignShow = await foreign.GetAtAsync($"{Path}/{created.Id()}");
        using var deniedShow = await denied.GetAtAsync($"{Path}/{created.Id()}");
        using var foreignUpdate = await foreign.PatchAsJsonAsync($"{Path}/{created.Id()}", new { duty_rate_notes = "Edited by another tenant" });
        using var foreignCreate = await foreign.PostAsJsonAsync(Path, new { code = NextCode(6), description = new { en = "Foreign" } });
        using var deniedCreate = await denied.PostAsJsonAsync(Path, new { code = NextCode(6), description = new { en = "Denied" } });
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
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Path);
        using var unauthenticatedWrite = await anonymous.PostAsJsonAsync(Path, new { });
        using var readerRead = await reader.GetAtAsync(Path);
        using var readerWrite = await reader.PostAsJsonAsync(Path, new { code = NextCode(6), description = new { en = "Nope" } });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticatedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        Assert.Equal("read_only_access", (await readerWrite.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task UnknownCodes_AreNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("Taric");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var missing = $"{Path}/{Guid.CreateVersion7()}";

        using var show = await client.GetAtAsync(missing);
        using var update = await client.PatchAsJsonAsync(missing, new { is_active = false });
        using var delete = await client.DeleteAtAsync(missing);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    private static string NextCode(int length) =>
        "85" + Interlocked.Increment(ref _sequence).ToString("D" + (length - 2).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
}
