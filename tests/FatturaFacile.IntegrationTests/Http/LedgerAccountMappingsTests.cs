// <copyright file="LedgerAccountMappingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerAccountMappingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheMappingWithItsDefaults()
    {
        var world = await factory.SeedLedgerWorldAsync("MapCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");

        using var response = await http.PostAsJsonAsync(MappingsRoot, MappingBody(source.Id()));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("1000", "ch_kmu_pme", "it_general_ledger", "22.02"), (data.GetProperty("source_account_code").GetString(), data.GetProperty("source_standard").GetString(), data.GetProperty("target_standard").GetString(), data.GetProperty("target_account_code").GetString()));
        Assert.Equal(("direct", true, true), (data.GetProperty("mapping_type").GetString(), data.GetProperty("is_bidirectional").GetBoolean(), data.GetProperty("is_active").GetBoolean()));
        Assert.Equal(100m, data.GetProperty("allocation_percentage").GetDecimal());
    }

    [Fact]
    public async Task Create_LinksAnExistingTargetAccount()
    {
        var world = await factory.SeedLedgerWorldAsync("MapTarget");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var target = await http.CreateAccountAsync("22.02");
        var body = MappingBody(source.Id());
        body["target_account_id"] = target.Id();
        body["mapping_type"] = "split";
        body["allocation_percentage"] = 60.5;
        body["is_bidirectional"] = false;
        body["notes"] = "Half";

        var data = await http.CreateMappingAsync(body);

        Assert.Equal(target.Id(), data.GetProperty("target_account_id").GetString());
        Assert.Equal(("split", false, "Half"), (data.GetProperty("mapping_type").GetString(), data.GetProperty("is_bidirectional").GetBoolean(), data.GetProperty("notes").GetString()));
        Assert.Equal(60.5m, data.GetProperty("allocation_percentage").GetDecimal());
    }

    [Fact]
    public async Task Create_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("MapInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        _ = await http.CreateMappingAsync(MappingBody(source.Id()));
        var selfBody = MappingBody(source.Id(), "x");
        selfBody["target_account_id"] = source.Id();
        var typeBody = MappingBody(source.Id(), "y");
        typeBody["mapping_type"] = "bogus";
        var lowBody = MappingBody(source.Id(), "z");
        lowBody["allocation_percentage"] = 0;
        var highBody = MappingBody(source.Id(), "w");
        highBody["allocation_percentage"] = 100.5;
        var wrongTypes = MappingBody(source.Id(), "v");
        wrongTypes["is_bidirectional"] = "sometimes";
        wrongTypes["allocation_percentage"] = "lots";

        using var empty = await http.PostAsJsonAsync(MappingsRoot, new { });
        using var unknownSource = await http.PostAsJsonAsync(MappingsRoot, MappingBody(Guid.NewGuid().ToString()));
        using var duplicate = await http.PostAsJsonAsync(MappingsRoot, MappingBody(source.Id()));
        using var self = await http.PostAsJsonAsync(MappingsRoot, selfBody);
        using var badType = await http.PostAsJsonAsync(MappingsRoot, typeBody);
        using var low = await http.PostAsJsonAsync(MappingsRoot, lowBody);
        using var high = await http.PostAsJsonAsync(MappingsRoot, highBody);
        using var wrong = await http.PostAsJsonAsync(MappingsRoot, wrongTypes);

        Assert.All(new[] { empty, unknownSource, duplicate, self, badType, low, high, wrong }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        var emptyErrors = (await empty.ReadJsonAsync()).GetProperty("errors");
        Assert.True(emptyErrors.TryGetProperty("source_account_id", out _));
        Assert.True(emptyErrors.TryGetProperty("target_standard", out _));
        Assert.True(emptyErrors.TryGetProperty("target_account_code", out _));
        Assert.True(emptyErrors.TryGetProperty("target_account_name", out _));
        Assert.True((await unknownSource.ReadJsonAsync()).GetProperty("errors").TryGetProperty("source_account_id", out _));
        Assert.True((await duplicate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("target_account_code", out _));
        Assert.True((await self.ReadJsonAsync()).GetProperty("errors").TryGetProperty("target_account_id", out _));
        Assert.True((await badType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("mapping_type", out _));
        Assert.True((await low.ReadJsonAsync()).GetProperty("errors").TryGetProperty("allocation_percentage", out _));
        Assert.True((await high.ReadJsonAsync()).GetProperty("errors").TryGetProperty("allocation_percentage", out _));
        var wrongErrors = (await wrong.ReadJsonAsync()).GetProperty("errors");
        Assert.True(wrongErrors.TryGetProperty("is_bidirectional", out _));
        Assert.True(wrongErrors.TryGetProperty("allocation_percentage", out _));
    }

    [Fact]
    public async Task Create_RejectsAnAllocationAbove100PercentForTheSameStandard()
    {
        var world = await factory.SeedLedgerWorldAsync("MapAllocation");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var first = MappingBody(source.Id(), "a");
        first["allocation_percentage"] = 70;
        _ = await http.CreateMappingAsync(first);
        var second = MappingBody(source.Id(), "b");
        second["allocation_percentage"] = 40;
        var inactive = MappingBody(source.Id(), "c");
        inactive["allocation_percentage"] = 40;
        inactive["is_active"] = false;

        using var tooMuch = await http.PostAsJsonAsync(MappingsRoot, second);
        using var inactiveOk = await http.PostAsJsonAsync(MappingsRoot, inactive);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).GetProperty("errors").TryGetProperty("allocation_percentage", out _));
        Assert.Equal(HttpStatusCode.Created, inactiveOk.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheMappingOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("MapIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var key = "map-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(MappingsRoot, MappingBody(source.Id()), key);
        using var replay = await http.PostIdempotentAsync(MappingsRoot, MappingBody(source.Id()), key);
        var list = await http.ReadDataAsync(MappingsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task List_FiltersAndReturnsTheIncomingMappingsAndTheTree()
    {
        var world = await factory.SeedLedgerWorldAsync("MapList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var cash = await http.CreateAccountAsync("1000");
        var bank = await http.CreateAccountAsync("1020");
        _ = await http.CreateMappingAsync(MappingBody(cash.Id(), "22.02"));
        var reverse = MappingBody(bank.Id(), "1000");
        reverse["source_standard"] = "it_general_ledger";
        reverse["target_standard"] = "ch_kmu_pme";
        reverse["target_account_id"] = cash.Id();
        _ = await http.CreateMappingAsync(reverse);
        var inactive = MappingBody(cash.Id(), "off");
        inactive["is_active"] = false;
        _ = await http.CreateMappingAsync(inactive);

        using var all = await http.GetAtAsync(MappingsRoot);
        var allJson = await all.ReadJsonAsync();
        var bySource = await http.GetAtAsync($"{MappingsRoot}?source_account_id={cash.Id()}");
        var bySourceJson = await bySource.ReadJsonAsync();
        var byStandard = await http.ReadDataAsync($"{MappingsRoot}?source_standard=it_general_ledger&target_standard=ch_kmu_pme");
        var active = await http.ReadDataAsync($"{MappingsRoot}?is_active=true");
        var off = await http.ReadDataAsync($"{MappingsRoot}?is_active=false");

        Assert.Equal(3, allJson.GetProperty("data").GetArrayLength());
        Assert.Equal(0, allJson.GetProperty("meta").GetProperty("incoming").GetArrayLength());
        Assert.Equal(2, allJson.GetProperty("meta").GetProperty("tree").GetArrayLength());
        Assert.Equal(2, bySourceJson.GetProperty("data").GetArrayLength());
        var incoming = Assert.Single(bySourceJson.GetProperty("meta").GetProperty("incoming").EnumerateArray());
        Assert.Equal("1020", incoming.GetProperty("source_account_code").GetString());
        Assert.Equal(1, byStandard.GetArrayLength());
        Assert.Equal(2, active.GetArrayLength());
        Assert.Equal(1, off.GetArrayLength());
    }

    [Fact]
    public async Task Update_WithPutAndPatchReplacesTheMapping()
    {
        var world = await factory.SeedLedgerWorldAsync("MapUpdate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var mapping = await http.CreateMappingAsync(MappingBody(source.Id()));
        var put = MappingBody(source.Id());
        put["target_account_name"] = "Renamed";
        var patch = MappingBody(source.Id());
        patch["notes"] = "Patched";

        using var putResponse = await http.PutAsJsonAsync($"{MappingsRoot}/{mapping.Id()}", put);
        using var patchResponse = await http.PatchAsJsonAsync($"{MappingsRoot}/{mapping.Id()}", patch);
        var list = await http.ReadDataAsync(MappingsRoot);

        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);
        Assert.Equal("Renamed", (await putResponse.ReadJsonAsync()).GetProperty("data").GetProperty("target_account_name").GetString());
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
        Assert.Equal("Patched", (await patchResponse.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString());
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Update_ReturnsNotFoundAndRejectsInvalidBodies()
    {
        var world = await factory.SeedLedgerWorldAsync("MapUpd404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        // The shares of one account towards one standard cannot exceed 100: two targets take half each
        var first = MappingBody(source.Id());
        first["allocation_percentage"] = 50;
        var mapping = await http.CreateMappingAsync(first);
        var other = MappingBody(source.Id(), "other");
        other["allocation_percentage"] = 50;
        _ = await http.CreateMappingAsync(other);

        using var missing = await http.PutAsJsonAsync($"{MappingsRoot}/{Guid.NewGuid()}", MappingBody(source.Id()));
        using var invalid = await http.PutAsJsonAsync($"{MappingsRoot}/{mapping.Id()}", new { });
        using var clash = await http.PutAsJsonAsync($"{MappingsRoot}/{mapping.Id()}", other);

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheMapping()
    {
        var world = await factory.SeedLedgerWorldAsync("MapDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await http.CreateAccountAsync("1000");
        var mapping = await http.CreateMappingAsync(MappingBody(source.Id()));

        using var delete = await http.DeleteAtAsync($"{MappingsRoot}/{mapping.Id()}");
        using var again = await http.DeleteAtAsync($"{MappingsRoot}/{mapping.Id()}");
        var list = await http.ReadDataAsync(MappingsRoot);
        var json = await delete.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task SeedDefaults_CreatesTheMappingsOfTheImportedChartsAndIsIdempotent()
    {
        var world = await factory.SeedLedgerWorldAsync("MapSeed");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.ImportTemplateAsync("ch_kmu_pme", includeDefaultMappings: false);

        using var first = await http.PostAsJsonAsync($"{MappingsRoot}/seed-defaults?source_standard=ch_kmu_pme", new { });
        using var second = await http.PostAsJsonAsync($"{MappingsRoot}/seed-defaults?source_standard=ch_kmu_pme", new { });
        var list = await http.ReadDataAsync(MappingsRoot);

        Assert.Equal(48, (await first.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
        Assert.Equal(0, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
        Assert.Equal(48, list.GetArrayLength());
    }

    [Fact]
    public async Task SeedDefaults_WithoutABodyOrAFilterSeedsEveryTemplate()
    {
        var world = await factory.SeedLedgerWorldAsync("MapSeedAll");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.ImportTemplateAsync("it_general_ledger", includeDefaultMappings: false);
        using var content = new StringContent(string.Empty, System.Text.Encoding.UTF8, "application/json");

        using var response = await http.PostAsync(new Uri($"{MappingsRoot}/seed-defaults", UriKind.Relative), content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(48, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task SeedDefaults_WithAnUnknownTemplateCreatesNothing()
    {
        var world = await factory.SeedLedgerWorldAsync("MapSeedNone");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{MappingsRoot}/seed-defaults", new { source_standard = "nothing" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, (await response.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
    }

    [Fact]
    public async Task Mappings_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("MapIsolation");
        var other = await factory.SeedLedgerWorldAsync("MapIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreignSource = await otherHttp.CreateAccountAsync("1000");
        var foreign = await otherHttp.CreateMappingAsync(MappingBody(foreignSource.Id()));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ownSource = await http.CreateAccountAsync("2000");

        var list = await http.ReadDataAsync(MappingsRoot);
        using var delete = await http.DeleteAtAsync($"{MappingsRoot}/{foreign.Id()}");
        using var update = await http.PutAsJsonAsync($"{MappingsRoot}/{foreign.Id()}", MappingBody(ownSource.Id()));
        using var createOnForeign = await http.PostAsJsonAsync(MappingsRoot, MappingBody(foreignSource.Id(), "stolen"));

        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, createOnForeign.StatusCode);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedLedgerWorldAsync("MapAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await owner.CreateAccountAsync("1000");
        var mapping = await owner.CreateMappingAsync(MappingBody(source.Id()));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = MappingBody(source.Id(), "new");
        var item = $"{MappingsRoot}/{mapping.Id()}";
        var seed = $"{MappingsRoot}/seed-defaults";

        using var anonymousList = await anonymous.GetAtAsync(MappingsRoot);
        using var deniedList = await denied.GetAtAsync(MappingsRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(MappingsRoot, body);
        using var readerList = await reader.GetAtAsync(MappingsRoot);
        using var readerCreate = await reader.PostAsJsonAsync(MappingsRoot, body);
        using var readerSeed = await reader.PostAsJsonAsync(seed, new { });
        using var readerPut = await reader.PutAsJsonAsync(item, body);
        using var readerPatch = await reader.PatchAsJsonAsync(item, body);
        using var readerDelete = await reader.DeleteAtAsync(item);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerSeed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(MappingsRoot, new { });
        using var seed = await client.PostAsJsonAsync($"{MappingsRoot}/seed-defaults", new { });
        using var update = await client.PutAsJsonAsync($"{MappingsRoot}/{id}", new { });
        using var delete = await client.DeleteAtAsync($"{MappingsRoot}/{id}");

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)seed.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }
}
