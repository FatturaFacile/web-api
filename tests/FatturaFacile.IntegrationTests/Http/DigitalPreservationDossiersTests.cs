// <copyright file="DigitalPreservationDossiersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DigitalPreservationAdminTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The procedure dossiers of the digital preservation over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DigitalPreservationDossiersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>A dossier is written as the next draft version, hashed and listed newest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_WritesTheNextDraftVersion()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDossierStore");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var emptyList = await reader.GetAtAsync(Dossiers);

        using var first = await owner.PostAsJsonAsync(Dossiers, DossierBody("First"));
        using var second = await owner.PostAsJsonAsync(Dossiers, DossierBody("Second"));
        using var listed = await reader.GetAtAsync(Dossiers);
        var one = (await first.ReadJsonAsync()).GetProperty("data");
        var two = (await second.ReadJsonAsync()).GetProperty("data");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var stored = await factory.StoredDossiersAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, emptyList.StatusCode);
        Assert.Empty((await emptyList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(1, one.GetProperty("version").GetInt32());
        Assert.Equal(2, two.GetProperty("version").GetInt32());
        Assert.Equal("draft", one.GetProperty("status").GetString());
        Assert.Equal("First", one.GetProperty("title").GetString());
        Assert.Equal("2026-01-01", one.GetProperty("valid_from").GetString());
        Assert.Equal(64, one.GetProperty("content_sha256").GetString()!.Length);
        Assert.NotEqual(one.GetProperty("content_sha256").GetString(), two.GetProperty("content_sha256").GetString());
        Assert.Equal(JsonValueKind.Null, one.GetProperty("approved_by").ValueKind);
        Assert.Equal(JsonValueKind.Null, one.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(new[] { 2, 1 }, rows.Select(r => r.GetProperty("version").GetInt32()));
        Assert.Equal(2, stored.Count);
    }

    /// <summary>A dossier needs every text and a date, within the limits.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_RefusesWhatIsInvalid()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDossierInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        foreach (var field in new[] { "title", "organisation_description", "responsibilities", "process_description", "technical_description", "security_measures", "periodic_check_policy", "valid_from" })
        {
            var body = JsonSerializer.SerializeToElement(DossierBody()).EnumerateObject().ToDictionary(p => p.Name, p => (object?)p.Value.Clone());
            _ = body.Remove(field);
            using var missing = await owner.PostAsJsonAsync(Dossiers, body);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
            Assert.Contains(field, (await missing.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name));
        }

        using var blank = await owner.PostAsJsonAsync(Dossiers, new { title = "  ", organisation_description = "a", responsibilities = "a", process_description = "a", technical_description = "a", security_measures = "a", periodic_check_policy = "a", valid_from = "2026-01-01" });
        using var longTitle = await owner.PostAsJsonAsync(Dossiers, new { title = new string('t', 201), organisation_description = "a", responsibilities = "a", process_description = "a", technical_description = "a", security_measures = "a", periodic_check_policy = "a", valid_from = "2026-01-01" });
        using var longText = await owner.PostAsJsonAsync(Dossiers, new { title = "t", organisation_description = new string('a', 20001), responsibilities = "a", process_description = "a", technical_description = "a", security_measures = "a", periodic_check_policy = "a", valid_from = "2026-01-01" });
        using var badDate = await owner.PostAsJsonAsync(Dossiers, new { title = "t", organisation_description = "a", responsibilities = "a", process_description = "a", technical_description = "a", security_measures = "a", periodic_check_policy = "a", valid_from = "tomorrow" });
        using var longest = await owner.PostAsJsonAsync(Dossiers, new { title = new string('t', 200), organisation_description = new string('a', 20000), responsibilities = "a", process_description = "a", technical_description = "a", security_measures = "a", periodic_check_policy = "a", valid_from = "2026-01-01" });
        using var readOnly = await reader.PostAsJsonAsync(Dossiers, DossierBody());
        using var denied = await member.PostAsJsonAsync(Dossiers, DossierBody());
        using var unauthorized = await anonymous.PostAsJsonAsync(Dossiers, DossierBody());
        using var deniedList = await member.GetAtAsync(Dossiers);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blank.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longTitle.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longText.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, longest.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    /// <summary>Approving puts the dossier in force and supersedes the one that was; a dossier is approved once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Approve_PutsTheDossierInForce()
    {
        var world = await factory.SeedPurchasesWorldAsync("PresDossierApprove");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddAccountantAsync(world.Tenant, "PresDossierApprove"));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (_, adminEmail) = await factory.AddAdministratorAsync(world.Tenant, "dossier");
        using var administrator = await factory.CreateBearerClientAsync(adminEmail);
        var first = await factory.SeedDossierAsync(world.Tenant, 1);
        var second = await factory.SeedDossierAsync(world.Tenant, 2);
        var foreign = await factory.SeedDossierAsync(world.Foreign, 1);

        using var byAccountant = await accountant.PostAtAsync($"{Dossiers}/{first}/approve");
        using var readOnly = await reader.PostAtAsync($"{Dossiers}/{first}/approve");
        using var denied = await member.PostAtAsync($"{Dossiers}/{first}/approve");
        using var unauthorized = await anonymous.PostAtAsync($"{Dossiers}/{first}/approve");
        using var other = await owner.PostAtAsync($"{Dossiers}/{foreign}/approve");
        using var unknown = await owner.PostAtAsync($"{Dossiers}/{Guid.NewGuid()}/approve");
        using var approvedFirst = await owner.PostAtAsync($"{Dossiers}/{first}/approve");
        using var approvedSecond = await administrator.PostAtAsync($"{Dossiers}/{second}/approve");
        using var again = await owner.PostAtAsync($"{Dossiers}/{second}/approve");
        using var superseded = await owner.PostAtAsync($"{Dossiers}/{first}/approve");
        var body = (await approvedFirst.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.StoredDossiersAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.Forbidden, byAccountant.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal("preservation_dossier_not_found", (await other.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approvedFirst.StatusCode);
        Assert.Equal("approved", body.GetProperty("status").GetString());
        Assert.Equal(world.Owner, body.GetProperty("approved_by").GetGuid());
        Assert.Equal(JsonValueKind.String, body.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, approvedSecond.StatusCode);
        Assert.Equal(new[] { PreservationDossierStatuses.Superseded, PreservationDossierStatuses.Approved }, stored.Select(d => d.Status));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("preservation_dossier_not_draft", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, superseded.StatusCode);
    }
}
