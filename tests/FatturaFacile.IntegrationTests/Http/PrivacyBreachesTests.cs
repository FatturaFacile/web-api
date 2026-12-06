// <copyright file="PrivacyBreachesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PrivacyBreachesTests(PrivacyFactory factory) : IClassFixture<PrivacyFactory>
{
    [Fact]
    public async Task Store_CreatesTheIncidentWithTheStatutoryDeadline()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-store");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await client.CreateAsync(PrivacyTestSupport.Breaches, new { title = "Lost laptop", jurisdiction = BreachJurisdictions.BothChIt, severity = BreachSeverities.High, risk_to_rights_and_freedoms = BreachRisks.Likely, affected_subjects_count = 5, affected_data_categories = new[] { "Identity", "Contact" }, detected_at = "2026-03-01T10:00:00Z" });

        Assert.Matches("^BRE-\\d{4}-\\d{4}$", data.GetProperty("incident_code").GetString());
        Assert.Equal(BreachStatuses.Investigating, data.GetProperty("status").GetString());
        Assert.Equal(TimeSpan.FromHours(72), data.GetProperty("notification_deadline_72h").GetDateTime() - data.GetProperty("detected_at").GetDateTime());
        Assert.Equal(2, data.GetProperty("affected_data_categories").GetArrayLength());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
    }

    [Fact]
    public async Task Store_TwoIncidents_GetDistinctCodes()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-codes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("One"));
        var second = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("Two"));

        Assert.NotEqual(first.GetProperty("incident_code").GetString(), second.GetProperty("incident_code").GetString());
    }

    [Fact]
    public async Task Store_WithoutTheRequiredFields_ReturnsEveryError()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(PrivacyTestSupport.Breaches, new { });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var key in new[] { "title", "jurisdiction", "severity", "risk_to_rights_and_freedoms" })
        {
            Assert.True(body.HasError(key), key);
        }
    }

    [Fact]
    public async Task Store_WithInvalidValues_IsRejected()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-invalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(PrivacyTestSupport.Breaches, new { title = "t", jurisdiction = BreachJurisdictions.BothChIt, severity = "huge", risk_to_rights_and_freedoms = BreachRisks.Likely, affected_subjects_count = "many", status = "gone" });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(body.HasError("severity"));
        Assert.True(body.HasError("affected_subjects_count"));
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-update");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody());

        using var response = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{created.Id()}", new { title = "Renamed", status = BreachStatuses.Contained, containment_measures = "Wiped" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Renamed", data.GetProperty("title").GetString());
        Assert.Equal(BreachStatuses.Contained, data.GetProperty("status").GetString());
        Assert.Equal("Wiped", data.GetProperty("containment_measures").GetString());
        Assert.Equal(BreachSeverities.High, data.GetProperty("severity").GetString());
    }

    [Fact]
    public async Task Update_WithAnInvalidStatus_IsRejected()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-update-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody());

        using var response = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{created.Id()}", new { status = "gone" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("status"));
    }

    [Fact]
    public async Task Update_AnUnknownIncident_IsNotFound()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-update-404");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{Guid.CreateVersion7()}", new { title = "x" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Index_PaginatesAndSorts()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-index");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var title in new[] { "Charlie", "Alpha", "Bravo" })
        {
            _ = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody(title));
        }

        using var sorted = await client.GetAtAsync($"{PrivacyTestSupport.Breaches}?sort_by=title&sort_dir=asc&per_page=100");
        using var page = await client.GetAtAsync($"{PrivacyTestSupport.Breaches}?sort_by=title&sort_dir=asc&per_page=2&page=2");
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(["Alpha", "Bravo", "Charlie"], (await sorted.ReadJsonAsync()).Strings("title"));
        Assert.Equal(["Charlie"], pageBody.Strings("title"));
        Assert.Equal(3, pageBody.GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ActiveCountdown_ListsOnlyTheIncidentsStillToNotify()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-countdown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("Open"));
        var notified = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("Notified"));
        var closed = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("Closed"));
        using var notify = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{notified.Id()}", new { authority_notified_at = "2026-03-02T10:00:00Z" });
        using var close = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{closed.Id()}", new { status = BreachStatuses.Closed });

        using var response = await client.GetAtAsync($"{PrivacyTestSupport.Breaches}/active-countdown");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([open.Id()], body.GetProperty("data").EnumerateArray().Select(row => row.Id()));
    }

    [Fact]
    public async Task NotificationDossier_ReturnsTheFactsAndTheAuthority()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-dossier");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await client.CreateAsync(PrivacyTestSupport.Breaches, PrivacyTestSupport.BreachBody("Dossier"));

        using var response = await client.GetAtAsync($"{PrivacyTestSupport.Breaches}/{created.Id()}/notification-dossier");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Dossier", data.GetProperty("facts").GetProperty("title").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("authorities").ValueKind);
    }

    [Fact]
    public async Task Incidents_OfAnotherTenant_AreInvisible()
    {
        var world = await factory.SeedPrivacyWorldAsync("breach-tenancy");
        var foreignId = await factory.AddForeignIncidentIdAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var index = await client.GetAtAsync(PrivacyTestSupport.Breaches);
        using var update = await client.PutJsonAsync($"{PrivacyTestSupport.Breaches}/{foreignId}", new { title = "x" });
        using var dossier = await client.GetAtAsync($"{PrivacyTestSupport.Breaches}/{foreignId}/notification-dossier");

        Assert.Empty((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, dossier.StatusCode);
    }
}
