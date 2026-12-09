// <copyright file="AcademyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AcademyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AcademyTestSupport.Root;

    [Fact]
    public async Task EveryPrivateEndpoint_RequiresAuthentication()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { "/contextual-help?route=/a", "/tracks", $"/tracks/{id}", $"/tracks/{id}/certificate", "/progress", $"/classroom/cohorts/{id}/dashboard" })
        {
            using var response = await client.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { $"/missions/{id}/start", $"/missions/{id}/verify-step", "/classroom/cohorts", "/classroom/join" })
        {
            using var response = await client.PostAsJsonAsync(Root + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PostAsJsonAsync(Root + "/classroom/join", new { join_code = "ABCD" });

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Fact]
    public async Task Catalogue_IsServedInTheRequestedOrUserLanguage()
    {
        var world = await factory.SeedAcademyWorldAsync("AcademyCatalogue");
        using var student = await factory.CreateBearerClientAsync(world.StudentEmail);

        var tracks = await DataAsync(await student.GetAtAsync(Root + "/tracks"));
        var german = await DataAsync(await student.GetAtAsync($"{Root}/tracks/{tracks[0].Id()}?locale=de"));
        var progress = await DataAsync(await student.GetAtAsync(Root + "/progress?locale=en"));
        using var unknown = await student.GetAtAsync($"{Root}/tracks/{Guid.CreateVersion7()}");
        using var invalid = await student.GetAtAsync(Root + "/tracks?locale=es");

        Assert.Equal(5, tracks.GetArrayLength());
        Assert.Equal("Contabilità svizzera per PMI", tracks[0].GetProperty("title").GetString());
        Assert.Equal(3, tracks[0].GetProperty("missions").GetArrayLength());
        Assert.Equal("Schweizer Buchhaltung für KMU", german.GetProperty("title").GetString());
        Assert.Equal(0, progress.GetProperty("total_xp").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task ContextualHelp_MatchesTheScreenAndFallsBackToTheGenericArticle()
    {
        var world = await factory.SeedAcademyWorldAsync("AcademyHelp");
        using var student = await factory.CreateBearerClientAsync(world.StudentEmail);

        var invoices = await DataAsync(await student.GetAtAsync(Root + "/contextual-help?route=%2Fsales%2Finvoices%3Fpage%3D2&locale=en"));
        var generic = await DataAsync(await student.GetAtAsync(Root + "/contextual-help?route=/nowhere"));
        using var missingRoute = await student.GetAtAsync(Root + "/contextual-help");

        Assert.Equal("/sales/invoices", invoices.GetProperty("route_pattern").GetString());
        Assert.Equal("Invoices", invoices.GetProperty("title").GetString());
        Assert.Equal("Filter by customer.", invoices.GetProperty("field_tooltips").GetProperty("customer").GetString());
        Assert.Equal("/*", generic.GetProperty("route_pattern").GetString());
        Assert.Equal("it-CH", generic.GetProperty("locale").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingRoute.StatusCode);
    }

    [Fact]
    public async Task Missions_LeadToACertificateThatAnybodyCanVerify()
    {
        var world = await factory.SeedAcademyWorldAsync("AcademyMissions");
        using var student = await factory.CreateBearerClientAsync(world.StudentEmail);
        using var peer = await factory.CreateBearerClientAsync(world.PeerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var track = (await DataAsync(await student.GetAtAsync(Root + "/tracks")))[0];
        var trackId = track.Id();
        var missions = track.GetProperty("missions").EnumerateArray().Select(m => m.Id()).ToList();

        using var notStarted = await student.PostAsJsonAsync($"{Root}/missions/{missions[0]}/verify-step", new { });
        using var unknown = await student.PostAsJsonAsync($"{Root}/missions/{Guid.CreateVersion7()}/start", new { });
        using var early = await student.GetAtAsync($"{Root}/tracks/{trackId}/certificate");
        foreach (var mission in missions)
        {
            using var started = await student.PostIdempotentAsync($"{Root}/missions/{mission}/start", new { }, "start-" + mission);
            using var replayed = await student.PostIdempotentAsync($"{Root}/missions/{mission}/start", new { }, "start-" + mission);
            Assert.Equal(HttpStatusCode.Created, started.StatusCode);
            Assert.Equal(HttpStatusCode.Created, replayed.StatusCode);
        }

        foreach (var name in new[] { "general_ledger.journal.posted", "invoicing.invoice.posted", "treasury.bank_reconciliation.completed" })
        {
            await factory.PublishErpEventAsync(world.TenantId, name);
        }

        var verified = await DataAsync(await student.PostAsJsonAsync($"{Root}/missions/{missions[0]}/verify-step", new { }));
        var progress = await DataAsync(await student.GetAtAsync(Root + "/progress"));
        var code = progress.GetProperty("tracks")[0].GetProperty("certificate_code").GetString()!;
        using var pdf = await student.GetAtAsync($"{Root}/tracks/{trackId}/certificate?locale=fr");
        using var foreignPdf = await peer.GetAtAsync($"{Root}/tracks/{trackId}/certificate");
        var open = await DataAsync(await anonymous.GetAtAsync($"{Root}/certificates/verify/{code.ToLowerInvariant()}?locale=de"));
        using var wrong = await anonymous.GetAtAsync(Root + "/certificates/verify/ACA-NOPE");
        using var badLocale = await anonymous.GetAtAsync($"{Root}/certificates/verify/{code}?locale=es");

        Assert.Equal(HttpStatusCode.NotFound, notStarted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, early.StatusCode);
        Assert.True(verified.GetProperty("completed").GetBoolean());
        Assert.Equal(350, progress.GetProperty("total_xp").GetInt32());
        Assert.Equal(3, progress.GetProperty("badges").GetArrayLength());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType!.MediaType);
        Assert.Equal($"academy-certificate-{code}.pdf", pdf.Content.Headers.ContentDisposition!.FileName);
        Assert.Equal(HttpStatusCode.NotFound, foreignPdf.StatusCode);
        Assert.Equal("Schweizer Buchhaltung für KMU", open.GetProperty("track_title").GetString());
        Assert.Equal(350, open.GetProperty("total_xp").GetInt32());
        Assert.False(open.TryGetProperty("user_id", out _));
        Assert.Equal(HttpStatusCode.NotFound, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLocale.StatusCode);
    }

    [Fact]
    public async Task ProductionTenants_CannotStartSandboxMissions()
    {
        var world = await factory.SeedAcademyWorldAsync("AcademyProduction", sandbox: false);
        using var student = await factory.CreateBearerClientAsync(world.StudentEmail);
        var mission = (await DataAsync(await student.GetAtAsync(Root + "/tracks")))[0].GetProperty("missions")[0].Id();

        using var response = await student.PostAsJsonAsync($"{Root}/missions/{mission}/start", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("academy_sandbox_required", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Classroom_IsFollowedByItsTeacherAndIsolatedByTenant()
    {
        var world = await factory.SeedAcademyWorldAsync("AcademyClass");
        var other = await factory.SeedAcademyWorldAsync("AcademyClassOther");
        using var teacher = await factory.CreateBearerClientAsync(world.StudentEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var peer = await factory.CreateBearerClientAsync(world.PeerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var trackId = (await DataAsync(await teacher.GetAtAsync(Root + "/tracks")))[0].Id();
        var body = new { name = "Class A", track_ids = new[] { trackId }, due_date = "2099-01-01" };

        using var invalid = await teacher.PostAsJsonAsync(Root + "/classroom/cohorts", new { track_ids = new[] { "x" }, due_date = "2000-01-01" });
        using var wrongTypes = await teacher.PostAsJsonAsync(Root + "/classroom/cohorts", new { name = 5 });
        using var created = await teacher.PostIdempotentAsync(Root + "/classroom/cohorts", body, "academy-cohort");
        using var replayed = await teacher.PostIdempotentAsync(Root + "/classroom/cohorts", body, "academy-cohort");
        var cohort = (await created.ReadJsonAsync()).GetProperty("data");
        var join = new { join_code = cohort.GetProperty("join_code").GetString()!.ToLowerInvariant() };
        var enrolled = await DataAsync(await peer.PostAsJsonAsync(Root + "/classroom/join", join));
        var again = await DataAsync(await peer.PostAsJsonAsync(Root + "/classroom/join", join));
        using var shortCode = await peer.PostAsJsonAsync(Root + "/classroom/join", new { join_code = "ab" });
        using var foreignJoin = await stranger.PostAsJsonAsync(Root + "/classroom/join", join);
        var path = $"{Root}/classroom/cohorts/{cohort.Id()}/dashboard";
        var dashboard = await DataAsync(await teacher.GetAtAsync(path));
        using var asOwner = await owner.GetAtAsync(path);
        using var asStudent = await peer.GetAtAsync(path);
        using var foreignDashboard = await stranger.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(cohort.Id(), (await replayed.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(cohort.Id(), enrolled.GetProperty("cohort_id").GetString());
        Assert.Equal(enrolled.GetProperty("enrolled_at").GetDateTime(), again.GetProperty("enrolled_at").GetDateTime(), TimeSpan.FromSeconds(1));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortCode.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignJoin.StatusCode);
        Assert.Equal("swiss-accounting-kmu", dashboard.GetProperty("assignments")[0].GetProperty("track_code").GetString());
        Assert.Equal("2099-01-01", dashboard.GetProperty("assignments")[0].GetProperty("due_date").GetString());
        Assert.Equal("User " + world.PeerEmail, dashboard.GetProperty("students")[0].GetProperty("name").GetString());
        Assert.Equal(3, dashboard.GetProperty("students")[0].GetProperty("missions_total").GetInt32());
        Assert.Equal(HttpStatusCode.OK, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asStudent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDashboard.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.True(response.IsSuccessStatusCode, response.ReasonPhrase);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
