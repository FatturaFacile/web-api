// <copyright file="HumanResourcesJobPostingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The job postings, the pipeline stages and the retention settings over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesJobPostingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Postings = Hr + "/job-postings";
    private const string Applications = Hr + "/job-applications";

    /// <summary>Postings are validated, created as drafts or open, and listed latest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Postings_AreValidated_Created_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrPostings");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var refs = await SeedReferencesAsync(world.Tenant);

        using var empty = await owner.PostAsJsonAsync(Postings, new { });
        using var invalid = await owner.PostAsJsonAsync(Postings, new
        {
            title = new string('t', 181),
            description = new string('d', 20_001),
            location = new string('l', 121),
            employment_type = (string?)null,
            status = "closed",
            department_id = Guid.NewGuid(),
            position_id = Guid.NewGuid(),
            opens_on = "2027-05-10",
            closes_on = "2027-05-09",
        });
        using var wrongTypes = await owner.PostAsJsonAsync(Postings, new { title = 5, department_id = "x", position_id = "y", opens_on = "soon", closes_on = 7, status = 1 });
        using var deniedRead = await reader.GetAtAsync(Postings);
        using var deniedWrite = await reader.PostAsJsonAsync(Postings, new { title = "Engineer" });
        Assert.True((await empty.ReadJsonAsync()).HasError("title"));

        var invalidErrors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "title", "description", "location", "employment_type", "status", "department_id", "position_id", "closes_on" })
        {
            Assert.True(invalidErrors.HasError(key), key);
        }

        var typeErrors = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "title", "department_id", "position_id", "opens_on", "closes_on", "status" })
        {
            Assert.True(typeErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);

        var draft = await owner.CreateAsync(Postings, new { title = "  Draft role  " });
        Assert.Equal("Draft role", draft.GetProperty("title").GetString());
        Assert.Equal("draft", draft.GetProperty("status").GetString());
        Assert.Equal("full_time", draft.GetProperty("employment_type").GetString());
        Assert.Equal(JsonValueKind.Null, draft.GetProperty("department_id").ValueKind);
        var open = await owner.CreateAsync(Postings, new
        {
            title = "Open role",
            description = "Build things",
            department_id = refs.Department,
            position_id = refs.Position,
            location = "Lugano",
            employment_type = "part_time",
            status = "open",
            opens_on = "2027-05-01",
            closes_on = "2027-05-31",
        });
        Assert.Equal("open", open.GetProperty("status").GetString());
        Assert.Equal("part_time", open.GetProperty("employment_type").GetString());
        Assert.Equal(refs.Department.ToString(), open.GetProperty("department_id").GetString());
        Assert.Equal("2027-05-31", open.GetProperty("closes_on").GetString());

        using var listed = await owner.GetAtAsync(Postings);
        Assert.Equal(["Open role", "Draft role"], (await listed.ReadJsonAsync()).Strings("title"));
    }

    /// <summary>A posting is closed once, the applications still in the pipeline get a retention date and no new application is taken.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Close_ClosesThePosting_AndSetsTheRetentionOfTheOpenApplications()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrPostingClose");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var posting = await owner.CreateAsync(Postings, new { title = "Closing role", status = "open" });
        var waiting = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Ada", last_name = "Lovelace", email = "ada@example.test" });
        var consenting = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Bob", last_name = "Babbage", email = "bob@example.test" });
        using var consent = await owner.PostAsJsonAsync($"{Applications}/{consenting.Id()}/consent", new { consent_until = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(400).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });
        Assert.Equal(HttpStatusCode.OK, consent.StatusCode);

        using var unknown = await owner.PostAsJsonAsync($"{Postings}/{Guid.NewGuid()}/close", new { });
        using var denied = await reader.PostAsJsonAsync($"{Postings}/{posting.Id()}/close", new { });
        using var closed = await owner.PostAsJsonAsync($"{Postings}/{posting.Id()}/close", new { });
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("closed", (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        using var shownWaiting = await owner.GetAtAsync($"{Applications}/{waiting.Id()}");
        using var shownConsenting = await owner.GetAtAsync($"{Applications}/{consenting.Id()}");
        var waitingRetention = DateOnly.Parse((await shownWaiting.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        var consentingRetention = DateOnly.Parse((await shownConsenting.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        Assert.InRange(waitingRetention, today.AddDays(179), today.AddDays(181));
        Assert.InRange(consentingRetention, today.AddDays(399), today.AddDays(401));

        using var late = await owner.PostAsJsonAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Late", last_name = "Comer", email = "late@example.test" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, late.StatusCode);
        Assert.True((await late.ReadJsonAsync()).HasError("job_posting_id"));
    }

    /// <summary>The first call creates the default stages, every later call lists the same ones.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Stages_AreCreatedOnFirstUse_AndListedInOrder()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrStages");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var first = await owner.GetAtAsync(Hr + "/pipeline-stages");
        using var second = await owner.GetAtAsync(Hr + "/pipeline-stages");
        using var denied = await reader.GetAtAsync(Hr + "/pipeline-stages");
        var firstBody = await first.ReadJsonAsync();
        var secondBody = await second.ReadJsonAsync();
        Assert.Equal(["Ricevuta", "Colloquio", "Offerta", "Assunta", "Respinta"], firstBody.Strings("name"));
        Assert.Equal(firstBody.Strings("id"), secondBody.Strings("id"));
        Assert.Equal(JsonValueKind.Null, firstBody.GetProperty("data")[0].GetProperty("outcome").ValueKind);
        Assert.Equal("hired", firstBody.GetProperty("data")[3].GetProperty("outcome").GetString());
        Assert.Equal("rejected", firstBody.GetProperty("data")[4].GetProperty("outcome").GetString());
        Assert.Equal(10, firstBody.GetProperty("data")[0].GetProperty("sort_order").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>The retention days are validated and saved once per company, and set the date a rejected application is erased by.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_AreValidated_Saved_AndUsedByTheRetention()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrRecruitingSettings");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { });
        using var low = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = 0 });
        using var high = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = 3651 });
        using var wrongType = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = "many" });
        using var denied = await reader.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = 30 });
        Assert.True((await empty.ReadJsonAsync()).HasError("retention_days"));
        Assert.True((await low.ReadJsonAsync()).HasError("retention_days"));
        Assert.True((await high.ReadJsonAsync()).HasError("retention_days"));
        Assert.True((await wrongType.ReadJsonAsync()).HasError("retention_days"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var saved = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = 30 });
        using var replaced = await owner.PutAsJsonAsync(Hr + "/recruiting-settings", new { retention_days = 45 });
        var savedData = (await saved.ReadJsonAsync()).GetProperty("data");
        var replacedData = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(30, savedData.GetProperty("retention_days").GetInt32());
        Assert.Equal(savedData.Id(), replacedData.Id());
        Assert.Equal(45, replacedData.GetProperty("retention_days").GetInt32());
        Assert.Single(await StoredSettingsAsync(world.Tenant));

        var posting = await owner.CreateAsync(Postings, new { title = "Retention role", status = "open" });
        var application = await owner.CreateAsync(Applications, new { job_posting_id = posting.Id(), first_name = "Eve", last_name = "Adams", email = "eve@example.test" });
        using var rejected = await owner.PostAsJsonAsync($"{Applications}/{application.Id()}/reject", new { });
        var retention = DateOnly.Parse((await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("retention_until").GetString()!, System.Globalization.CultureInfo.InvariantCulture);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        Assert.InRange(retention, today.AddDays(44), today.AddDays(46));
    }

    /// <summary>The positions analytics count the open postings of each position and in all.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PositionsAnalytics_CountTheOpenPostings()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrPostingAnalytics");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var refs = await SeedReferencesAsync(world.Tenant);
        _ = await owner.CreateAsync(Postings, new { title = "Engineer A", status = "open", position_id = refs.Position });
        _ = await owner.CreateAsync(Postings, new { title = "Engineer B", status = "open", position_id = refs.Position });
        _ = await owner.CreateAsync(Postings, new { title = "Engineer C", position_id = refs.Position });
        _ = await owner.CreateAsync(Postings, new { title = "Anyone", status = "open" });

        using var response = await owner.GetAtAsync(Hr + "/analytics/positions");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, data.GetProperty("open_job_postings").GetInt32());
        Assert.Equal(2, data.GetProperty("positions")[0].GetProperty("open_postings").GetInt32());
    }

    private Task<IReadOnlyList<RecruitingSetting>> StoredSettingsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
            (IReadOnlyList<RecruitingSetting>)await db.Set<RecruitingSetting>().IgnoreQueryFilters().Where(x => x.TenantId == tenant).ToListAsync());

    private Task<References> SeedReferencesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "ENG", Name = "Engineering" };
            var position = new Position { Code = "POS-E", Title = "Engineer", HeadcountBudget = 3, DepartmentId = department.Id };
            department.AssignTenant(tenant);
            position.AssignTenant(tenant);
            db.AddRange(department, position);
            await db.SaveChangesAsync();
            return new References(department.Id, position.Id);
        });

    private sealed record References(Guid Department, Guid Position);
}
