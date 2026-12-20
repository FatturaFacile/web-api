// <copyright file="PayrollWageTypesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The wage types of the payroll over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollWageTypesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>The setup seeds the standard catalog, and the wage types are created, changed and deleted.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task WageTypes_AreSeeded_Created_Changed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollWageTypes");
        var other = await factory.SeedPurchasesWorldAsync("PayrollWageTypesOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);

        using var empty = await owner.GetAsync($"{Root}/wage-types");
        using var firstSetup = await owner.PostAsync($"{Root}/setup", content: null);
        using var secondSetup = await owner.PostAsync($"{Root}/setup", content: null);
        using var listed = await owner.GetAsync($"{Root}/wage-types?per_page=200");
        var catalog = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var monthly = catalog.Single(w => string.Equals(w.GetProperty("code").GetString(), "1000", StringComparison.Ordinal));
        var bonus = catalog.Single(w => string.Equals(w.GetProperty("code").GetString(), "1100", StringComparison.Ordinal));

        Assert.Equal(0, (await empty.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.True((await firstSetup.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.False((await secondSetup.ReadJsonAsync()).GetProperty("data").GetProperty("changed").GetBoolean());
        Assert.True(catalog.Length > 30);
        Assert.True(monthly.GetProperty("is_system").GetBoolean());
        Assert.True(monthly.GetProperty("is_active").GetBoolean());
        Assert.False(monthly.GetProperty("is_generic").GetBoolean());
        Assert.Equal("Earning", monthly.GetProperty("kind").GetString());
        Assert.False(bonus.GetProperty("is_system").GetBoolean());
        Assert.True(bonus.GetProperty("is_irregular").GetBoolean());

        using var created = await owner.PostAsJsonAsync($"{Root}/wage-types", new
        {
            code = "7X",
            name = "Language bonus",
            kind = "Earning",
            subject_to_ahv = true,
            subject_to_alv = true,
            certificate_box = "1",
            sort_order = 77,
        });
        var wageType = (await created.ReadJsonAsync()).GetProperty("data");
        var id = wageType.GetProperty("id").GetString();
        using var duplicate = await owner.PostAsJsonAsync($"{Root}/wage-types", new { code = "7X", name = "Again", kind = "Earning" });
        using var elsewhere = await otherOwner.PostAsJsonAsync($"{Root}/wage-types", new { code = "7X", name = "Other company", kind = "Deduction" });

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal("7X", wageType.GetProperty("code").GetString());
        Assert.True(wageType.GetProperty("subject_to_ahv").GetBoolean());
        Assert.False(wageType.GetProperty("subject_to_bvg").GetBoolean());
        Assert.False(wageType.GetProperty("is_system").GetBoolean());
        Assert.True(wageType.GetProperty("is_active").GetBoolean());
        Assert.Equal(77, wageType.GetProperty("sort_order").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.OK, elsewhere.StatusCode);

        using var updated = await owner.PutAsJsonAsync($"{Root}/wage-types/{id}", new { code = "7X", name = "Language allowance", kind = "NonCash", subject_to_bvg = true, is_active = false, certificate_box = (string?)null });
        var changed = (await updated.ReadJsonAsync()).GetProperty("data");
        using var recoded = await owner.PutAsJsonAsync($"{Root}/wage-types/{id}", new { code = "7Y", name = "Language allowance", kind = "NonCash" });
        using var taken = await owner.PutAsJsonAsync($"{Root}/wage-types/{id}", new { code = "1100", name = "Language allowance", kind = "Earning" });
        var systemId = monthly.GetProperty("id").GetString();
        using var systemRecode = await owner.PutAsJsonAsync($"{Root}/wage-types/{systemId}", new { code = "1001", name = "Monthly salary", kind = "Earning" });
        using var systemRename = await owner.PutAsJsonAsync($"{Root}/wage-types/{systemId}", new { code = "1000", name = "Monthly pay", kind = "Earning" });

        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("Language allowance", changed.GetProperty("name").GetString());
        Assert.Equal("NonCash", changed.GetProperty("kind").GetString());
        Assert.True(changed.GetProperty("subject_to_ahv").GetBoolean());
        Assert.True(changed.GetProperty("subject_to_bvg").GetBoolean());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, changed.GetProperty("certificate_box").ValueKind);
        Assert.Equal(77, changed.GetProperty("sort_order").GetInt32());
        Assert.Equal(HttpStatusCode.OK, recoded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, systemRecode.StatusCode);
        Assert.True((await systemRecode.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.OK, systemRename.StatusCode);

        using var filtered = await owner.GetAsync($"{Root}/wage-types?filter_like[name]=Monthly pay");
        using var deleteSystem = await owner.DeleteAsync($"{Root}/wage-types/{systemId}");
        using var foreignDelete = await otherOwner.DeleteAsync($"{Root}/wage-types/{id}");
        using var foreignUpdate = await otherOwner.PutAsJsonAsync($"{Root}/wage-types/{id}", new { code = "7Z", name = "Stolen", kind = "Earning" });
        using var deleted = await owner.DeleteAsync($"{Root}/wage-types/{id}");
        using var deletedAgain = await owner.DeleteAsync($"{Root}/wage-types/{id}");
        using var updateDeleted = await owner.PutAsJsonAsync($"{Root}/wage-types/{id}", new { code = "7X", name = "Back", kind = "Earning" });
        using var recreated = await owner.PostAsJsonAsync($"{Root}/wage-types", new { code = "7X", name = "Recreated", kind = "Earning" });

        Assert.Single((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Conflict, deleteSystem.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, updateDeleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, recreated.StatusCode);
    }

    /// <summary>The wage type routes refuse bad bodies and strangers.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task WageTypes_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollWageTypeErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();

        using var empty = await owner.PostAsJsonAsync($"{Root}/wage-types", new { });
        using var bad = await owner.PostAsJsonAsync($"{Root}/wage-types", new { code = "toolong1", name = new string('n', 256), kind = "Bonus", certificate_box = new string('b', 11) });
        using var typed = await owner.PostAsJsonAsync($"{Root}/wage-types", new { code = "1", name = "N", kind = "Earning", subject_to_ahv = "yes", sort_order = "first", is_active = 5 });
        var emptyErrors = await empty.ReadJsonAsync();
        var badErrors = await bad.ReadJsonAsync();
        var typedErrors = await typed.ReadJsonAsync();
        using var unknownUpdate = await owner.PutAsJsonAsync($"{Root}/wage-types/{unknown}", new { code = "1", name = "N", kind = "Earning" });
        using var unknownDelete = await owner.DeleteAsync($"{Root}/wage-types/{unknown}");
        using var forbiddenList = await member.GetAsync($"{Root}/wage-types");
        using var forbiddenStore = await member.PostAsJsonAsync($"{Root}/wage-types", new { code = "1", name = "N", kind = "Earning" });
        using var forbiddenUpdate = await member.PutAsJsonAsync($"{Root}/wage-types/{unknown}", new { code = "1", name = "N", kind = "Earning" });
        using var forbiddenDelete = await member.DeleteAsync($"{Root}/wage-types/{unknown}");
        using var unauthorized = await anonymous.GetAsync($"{Root}/wage-types");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var field in new[] { "code", "name", "kind" })
        {
            Assert.True(emptyErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var field in new[] { "code", "name", "kind", "certificate_box" })
        {
            Assert.True(badErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        foreach (var field in new[] { "subject_to_ahv", "sort_order", "is_active" })
        {
            Assert.True(typedErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.NotFound, unknownUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }
}
