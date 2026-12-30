// <copyright file="PayrollAgreementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The collective labour agreements and their levels of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollAgreementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll/collective-agreements";

    /// <summary>An agreement is created, read, changed, listed with its levels and deleted.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Agreements_AreCreated_Read_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAgreements");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var created = await owner.PostAsJsonAsync(Root, new { code = "CCNL-M", name = "Metalworkers", weekly_hours = 38.5, installments = 14, fourteenth_month = 12, employer_inps_rate_percent = 30, notes = "Industry" });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString();
        using var minimal = await owner.PostAsJsonAsync(Root, new { code = "CCNL-B", name = "Basic" });
        var minimalData = (await minimal.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("CCNL-M", data.GetProperty("code").GetString());
        Assert.Equal("38.50", data.GetProperty("weekly_hours").GetString());
        Assert.Equal(14, data.GetProperty("installments").GetInt32());
        Assert.Equal(12, data.GetProperty("fourteenth_month").GetInt32());
        Assert.Equal("30.00", data.GetProperty("employer_inps_rate_percent").GetString());
        Assert.Equal("Industry", data.GetProperty("notes").GetString());
        Assert.False(data.GetProperty("is_generic").GetBoolean());
        Assert.Equal(0, data.GetProperty("levels").GetArrayLength());
        Assert.Equal("40.00", minimalData.GetProperty("weekly_hours").GetString());
        Assert.Equal(13, minimalData.GetProperty("installments").GetInt32());
        Assert.Equal(JsonValueKind.Null, minimalData.GetProperty("employer_inps_rate_percent").ValueKind);

        using var level = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { level = "B2", description = "Skilled", monthly_minimum = 3100.5 });
        var levelData = (await level.ReadJsonAsync()).GetProperty("data");
        var levelId = levelData.GetProperty("id").GetString();
        using var second = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { level = "A1", monthly_minimum = 0 });
        Assert.Equal(HttpStatusCode.Created, level.StatusCode);
        Assert.Equal(id, levelData.GetProperty("agreement_id").GetString());
        Assert.Equal("3100.50", levelData.GetProperty("monthly_minimum").GetString());
        Assert.Equal("Skilled", levelData.GetProperty("description").GetString());
        Assert.False(levelData.GetProperty("is_generic").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);

        using var changedLevel = await owner.PutAsJsonAsync($"{Root}/{id}/levels/{levelId}", new { level = "B3", monthly_minimum = 3200, description = (string?)null });
        var changedLevelData = (await changedLevel.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changedLevel.StatusCode);
        Assert.Equal("B3", changedLevelData.GetProperty("level").GetString());
        Assert.Equal("3200.00", changedLevelData.GetProperty("monthly_minimum").GetString());
        Assert.Equal(JsonValueKind.Null, changedLevelData.GetProperty("description").ValueKind);

        using var shown = await owner.GetAsync($"{Root}/{id}");
        var shownData = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, shownData.GetProperty("levels").GetArrayLength());
        Assert.Equal("A1", shownData.GetProperty("levels")[0].GetProperty("level").GetString());

        using var changed = await owner.PutAsJsonAsync($"{Root}/{id}", new { code = "CCNL-M", name = "Metalworkers 2026", weekly_hours = 40, notes = (string?)null, employer_inps_rate_percent = (decimal?)null });
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("Metalworkers 2026", changedData.GetProperty("name").GetString());
        Assert.Equal("40.00", changedData.GetProperty("weekly_hours").GetString());
        Assert.Equal(14, changedData.GetProperty("installments").GetInt32());
        Assert.Equal(JsonValueKind.Null, changedData.GetProperty("notes").ValueKind);
        Assert.Equal(JsonValueKind.Null, changedData.GetProperty("employer_inps_rate_percent").ValueKind);
        Assert.Equal(2, changedData.GetProperty("levels").GetArrayLength());

        using var listed = await owner.GetAsync(Root);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        // Every company also sees the shared agreements, which other tests of this class add
        Assert.Equal(2, rows.EnumerateArray().Count(row => !row.GetProperty("is_generic").GetBoolean()));
        Assert.Equal("CCNL-B", rows[0].GetProperty("code").GetString());
        Assert.Equal(2, rows[1].GetProperty("levels").GetArrayLength());

        using var removedLevel = await owner.DeleteAsync($"{Root}/{id}/levels/{levelId}");
        using var removedAgain = await owner.DeleteAsync($"{Root}/{id}/levels/{levelId}");
        using var afterLevel = await owner.GetAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.NoContent, removedLevel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(1, (await afterLevel.ReadJsonAsync()).GetProperty("data").GetProperty("levels").GetArrayLength());

        using var forbiddenDelete = await member.DeleteAsync($"{Root}/{id}");
        using var removed = await owner.DeleteAsync($"{Root}/{id}");
        using var gone = await owner.GetAsync($"{Root}/{id}");
        using var goneDelete = await owner.DeleteAsync($"{Root}/{id}");
        using var reusedCode = await owner.PostAsJsonAsync(Root, new { code = "CCNL-M", name = "Again" });
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, goneDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reusedCode.StatusCode);

        using var forbiddenRead = await member.GetAsync(Root);
        using var forbiddenWrite = await member.PostAsJsonAsync(Root, new { code = "X", name = "X" });
        using var unauthorized = await anonymous.GetAsync(Root);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The agreements and levels reject invalid bodies, unknown rows, duplicate codes and the changes of shared rows.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Agreements_RejectInvalidBodies_Duplicates_AndSharedRows()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollAgreementRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var shared = await SeedSharedAgreementAsync();

        using var created = await owner.PostAsJsonAsync(Root, new { code = "OWN", name = "Own" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var invalid = await owner.PostAsJsonAsync(Root, new { code = new string('c', 31), name = "n", weekly_hours = 81, installments = 11, fourteenth_month = 13, employer_inps_rate_percent = 101 });
        var invalidErrors = await invalid.ReadJsonAsync();
        using var badTypes = await owner.PostAsJsonAsync(Root, new { code = 5, name = "n", weekly_hours = "x", installments = "x" });
        using var duplicate = await owner.PostAsJsonAsync(Root, new { code = "OWN", name = "Other" });
        var duplicateErrors = await duplicate.ReadJsonAsync();
        using var sameCodeOnSelf = await owner.PutAsJsonAsync($"{Root}/{id}", new { code = "OWN", name = "Own renamed" });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { code = "Z", name = "Z" });
        using var unknownShow = await owner.GetAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "code", "weekly_hours", "installments", "fourteenth_month", "employer_inps_rate_percent" })
        {
            Assert.True(invalidErrors.HasError(field), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTypes.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True(duplicateErrors.HasError("code"));
        Assert.Equal(HttpStatusCode.OK, sameCodeOnSelf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);

        using var level = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { level = "L1", monthly_minimum = 10 });
        var levelId = (await level.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString();
        using var emptyLevel = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { });
        using var invalidLevel = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { level = new string('l', 31), description = new string('d', 256), monthly_minimum = -1 });
        var invalidLevelErrors = await invalidLevel.ReadJsonAsync();
        using var duplicateLevel = await owner.PostAsJsonAsync($"{Root}/{id}/levels", new { level = "L1", monthly_minimum = 20 });
        using var sameLevelOnSelf = await owner.PutAsJsonAsync($"{Root}/{id}/levels/{levelId}", new { level = "L1", monthly_minimum = 30 });
        using var levelOfUnknown = await owner.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/levels", new { level = "L1", monthly_minimum = 20 });
        using var unknownLevel = await owner.PutAsJsonAsync($"{Root}/{id}/levels/{Guid.NewGuid()}", new { level = "L2", monthly_minimum = 20 });
        using var unknownLevelDelete = await owner.DeleteAsync($"{Root}/{id}/levels/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyLevel.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidLevel.StatusCode);
        Assert.True(invalidLevelErrors.HasError("level"));
        Assert.True(invalidLevelErrors.HasError("description"));
        Assert.True(invalidLevelErrors.HasError("monthly_minimum"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicateLevel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sameLevelOnSelf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, levelOfUnknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLevel.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLevelDelete.StatusCode);

        using var sharedShown = await owner.GetAsync($"{Root}/{shared}");
        var sharedData = (await sharedShown.ReadJsonAsync()).GetProperty("data");
        using var sharedUpdate = await owner.PutAsJsonAsync($"{Root}/{shared}", new { code = "SH", name = "Changed" });
        using var sharedDelete = await owner.DeleteAsync($"{Root}/{shared}");
        using var sharedLevel = await owner.PostAsJsonAsync($"{Root}/{shared}/levels", new { level = "L1", monthly_minimum = 20 });
        Assert.Equal(HttpStatusCode.OK, sharedShown.StatusCode);
        Assert.True(sharedData.GetProperty("is_generic").GetBoolean());
        Assert.Equal(JsonValueKind.Null, sharedData.GetProperty("tenant_id").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, sharedUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, sharedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, sharedLevel.StatusCode);
    }

    private Task<Guid> SeedSharedAgreementAsync() => factory.InGlobalScopeAsync(async db =>
    {
        var row = new PayrollCollectiveAgreement { Code = "SH", Name = "Shared agreement" };
        row.AssignTenant(null);
        _ = db.Set<PayrollCollectiveAgreement>().Add(row);
        _ = await db.SaveChangesAsync();
        return row.Id;
    });
}
