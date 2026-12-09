// <copyright file="AdventureParksCrossCuttingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksCrossCuttingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AdventureParksTestSupport.Root;

    public static TheoryData<string> ReadPaths { get; } =
    [
        "/ppe",
        "/ppe/alerts",
        "/workshops",
        "/courses/daily-opening-check",
        "/slots",
        "/slots/availability",
        "/tickets",
        "/lookups",
        "/dashboard",
        "/school-bookings",
        "/school-bookings/quote?paying_students=10",
    ];

    public static TheoryData<string, string> WritePaths { get; } = new()
    {
        { "POST", "/ppe" },
        { "POST", "/ppe/batch" },
        { "PUT", "/ppe/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/ppe/00000000-0000-7000-8000-000000000001" },
        { "POST", "/ppe/00000000-0000-7000-8000-000000000001/inspections" },
        { "POST", "/courses/daily-opening-check" },
        { "POST", "/workshops" },
        { "PUT", "/workshops/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/workshops/00000000-0000-7000-8000-000000000001" },
        { "POST", "/slots" },
        { "PUT", "/slots/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/slots/00000000-0000-7000-8000-000000000001" },
        { "POST", "/tickets" },
        { "POST", "/tickets/00000000-0000-7000-8000-000000000001/assign-ppe" },
        { "POST", "/tickets/00000000-0000-7000-8000-000000000001/return-ppe" },
        { "POST", "/tickets/00000000-0000-7000-8000-000000000001/briefing" },
        { "POST", "/tickets/00000000-0000-7000-8000-000000000001/start-course" },
        { "POST", "/tickets/00000000-0000-7000-8000-000000000001/no-show" },
        { "POST", "/school-bookings" },
        { "PUT", "/school-bookings/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/school-bookings/00000000-0000-7000-8000-000000000001" },
        { "POST", "/school-bookings/00000000-0000-7000-8000-000000000001/confirm" },
        { "POST", "/school-bookings/00000000-0000-7000-8000-000000000001/complete" },
        { "POST", "/school-bookings/00000000-0000-7000-8000-000000000001/generate-fattura-pa" },
    };

    public static TheoryData<string, string> ManagePaths { get; } = new()
    {
        { "POST", "/ppe" },
        { "POST", "/ppe/batch" },
        { "PUT", "/ppe/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/ppe/00000000-0000-7000-8000-000000000001" },
        { "POST", "/workshops" },
        { "PUT", "/workshops/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/workshops/00000000-0000-7000-8000-000000000001" },
        { "POST", "/slots" },
        { "PUT", "/slots/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/slots/00000000-0000-7000-8000-000000000001" },
        { "POST", "/school-bookings" },
        { "PUT", "/school-bookings/00000000-0000-7000-8000-000000000001" },
        { "DELETE", "/school-bookings/00000000-0000-7000-8000-000000000001" },
        { "POST", "/school-bookings/00000000-0000-7000-8000-000000000001/confirm" },
        { "POST", "/school-bookings/00000000-0000-7000-8000-000000000001/complete" },
    };

    [Fact]
    public async Task EveryEndpoint_RequiresAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.CreateVersion7();

        foreach (var path in new[] { "/ppe", "/ppe/alerts", $"/ppe/{id}", $"/ppe/{id}/inspections", "/workshops", "/courses/daily-opening-check", "/slots", "/slots/availability", "/tickets", $"/tickets/{id}", "/tickets/by-code/ABC", "/lookups", "/dashboard", "/school-bookings", $"/school-bookings/{id}", "/school-bookings/quote" })
        {
            using var response = await anonymous.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { "/ppe", "/ppe/batch", $"/ppe/{id}/inspections", "/courses/daily-opening-check", "/workshops", "/slots", "/tickets", $"/tickets/{id}/assign-ppe", $"/tickets/{id}/return-ppe", $"/tickets/{id}/briefing", $"/tickets/{id}/start-course", $"/tickets/{id}/no-show", "/school-bookings", $"/school-bookings/{id}/confirm", $"/school-bookings/{id}/complete", $"/school-bookings/{id}/generate-fattura-pa" })
        {
            using var response = await anonymous.PostAsJsonAsync(Root + path, new { });
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        foreach (var path in new[] { $"/ppe/{id}", $"/workshops/{id}", $"/slots/{id}", $"/school-bookings/{id}" })
        {
            using var update = await anonymous.PutAsJsonAsync(Root + path, new { });
            using var delete = await anonymous.DeleteAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Unauthorized, update.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
        }
    }

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task ReadEndpoints_AreOpenToTheReadRolesAndClosedToTheOthers(string path)
    {
        var world = await factory.SeedAdventureParksWorldAsync("Read");

        foreach (var email in new[] { world.OwnerEmail, world.ManagerEmail, world.OperatorEmail, world.ReaderEmail, world.GrantedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var allowed = await client.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        }

        foreach (var email in new[] { world.MemberEmail, world.DeniedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var denied = await client.GetAtAsync(Root + path);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
            Assert.Equal("module_access_denied", await denied.ProblemCodeAsync());
        }
    }

    [Theory]
    [MemberData(nameof(WritePaths))]
    public async Task WriteEndpoints_AreClosedToReadOnlyRolesAndToPeopleWithoutAccess(string method, string path)
    {
        var world = await factory.SeedAdventureParksWorldAsync("Write");

        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var readOnly = await reader.SendAsync(Request(method, path));
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var noAccess = await member.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("read_only_access", await readOnly.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, noAccess.StatusCode);
        Assert.Equal("module_access_denied", await noAccess.ProblemCodeAsync());
    }

    [Theory]
    [MemberData(nameof(ManagePaths))]
    public async Task TheRegisterAndTheCatalogueAreReservedToManagers(string method, string path)
    {
        var world = await factory.SeedAdventureParksWorldAsync("Manage");

        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        using var response = await op.SendAsync(Request(method, path));

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("module_access_denied", await response.ProblemCodeAsync());
        Assert.Contains("adventure_parks_manage", (await response.ReadJsonAsync()).GetProperty("message").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task APersonGrantedTheWritePermissionManagesTheRegister_AndAnOperatorStillOperatesTheDesk()
    {
        var world = await factory.SeedAdventureParksWorldAsync("Grant");
        using var granted = await factory.CreateBearerClientAsync(world.GrantedEmail);
        using var op = await factory.CreateBearerClientAsync(world.OperatorEmail);
        var item = await granted.CreatePpeAsync(AdventureParksTestSupport.PpeBody("GR-1"));

        using var inspection = await op.PostAsJsonAsync($"{Root}/ppe/{item.Id()}/inspections", new { inspection_type = "DAILY_VISUAL", outcome = "PASS", inspected_on = "2026-06-15" });
        using var check = await op.PostAsJsonAsync(Root + "/courses/daily-opening-check", new { check_date = "2026-06-15", checked_by_name = "L", signature = "s", items = new[] { new { key = "signage", ok = true } } });

        Assert.Equal(HttpStatusCode.Created, inspection.StatusCode);
        Assert.Equal(HttpStatusCode.Created, check.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Root + "/ppe", AdventureParksTestSupport.PpeBody("CSRF-1"));
        using var withoutTokenDelete = await client.DeleteAtAsync($"{Root}/ppe/{Guid.CreateVersion7()}");
        using var request = new HttpRequestMessage(HttpMethod.Post, Root + "/ppe") { Content = JsonContent.Create(AdventureParksTestSupport.PpeBody("CSRF-1")) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        using var withoutTokenTicket = await client.PostAsJsonAsync(Root + "/tickets", new { });
        using var withoutTokenSlot = await client.PutAsJsonAsync($"{Root}/slots/{Guid.CreateVersion7()}", new { });
        using var withoutTokenDesk = await client.PostAsJsonAsync($"{Root}/tickets/{Guid.CreateVersion7()}/start-course", new { });
        using var withoutTokenSchool = await client.PostAsJsonAsync(Root + "/school-bookings", new { });
        using var withoutTokenInvoice = await client.PostAsJsonAsync($"{Root}/school-bookings/{Guid.CreateVersion7()}/generate-fattura-pa", new { });

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(419, (int)withoutTokenDelete.StatusCode);
        Assert.Equal(419, (int)withoutTokenTicket.StatusCode);
        Assert.Equal(419, (int)withoutTokenSlot.StatusCode);
        Assert.Equal(419, (int)withoutTokenDesk.StatusCode);
        Assert.Equal(419, (int)withoutTokenSchool.StatusCode);
        Assert.Equal(419, (int)withoutTokenInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Theory]
    [InlineData("/ppe")]
    [InlineData("/ppe/batch")]
    [InlineData("/workshops")]
    [InlineData("/courses/daily-opening-check")]
    public async Task Create_WithIdempotencyKey_ReplaysTheStoredResponse(string path)
    {
        var world = await factory.SeedAdventureParksWorldAsync("Idempotency");
        using var manager = await factory.CreateBearerClientAsync(world.ManagerEmail);
        var key = "park-" + Guid.NewGuid().ToString("N");
        object body = path switch
        {
            "/ppe" => AdventureParksTestSupport.PpeBody("IDEM-1"),
            "/ppe/batch" => new { category = "HELMET", prefix = "IDEM", count = 2, manufacturer_max_lifespan_date = "2099-01-01" },
            "/workshops" => new { code = "IDEM_SHOP", duration_minutes = 60, max_participants = 10, price_per_student = 5 },
            _ => new { check_date = "2026-06-15", checked_by_name = "L", signature = "s", items = new[] { new { key = "signage", ok = true } } },
        };

        using var first = await manager.PostIdempotentAsync(Root + path, body, key);
        using var replay = await manager.PostIdempotentAsync(Root + path, body, key);
        using var reused = await manager.PostIdempotentAsync(Root + path, new { other = 1 }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheSchoolInvoice_IsReservedToTheAccountingRoles()
    {
        var world = await factory.SeedAdventureParksWorldAsync("InvoiceRole");
        var path = $"{Root}/school-bookings/{Guid.CreateVersion7()}/generate-fattura-pa";

        foreach (var email in new[] { world.OperatorEmail, world.ManagerEmail, world.GrantedEmail })
        {
            using var client = await factory.CreateBearerClientAsync(email);
            using var response = await client.PostAsJsonAsync(path, new { });
            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            Assert.Equal("module_access_denied", await response.ProblemCodeAsync());
            Assert.Contains("adventure_parks_invoice", (await response.ReadJsonAsync()).GetProperty("message").GetString(), StringComparison.Ordinal);
        }

        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var allowed = await owner.PostAsJsonAsync(path, new { });
        Assert.Equal(HttpStatusCode.NotFound, allowed.StatusCode);
    }

    private static HttpRequestMessage Request(string method, string path) =>
        new(new HttpMethod(method), Root + path) { Content = JsonContent.Create(new { }) };
}
