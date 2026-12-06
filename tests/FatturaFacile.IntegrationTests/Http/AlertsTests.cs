// <copyright file="AlertsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Operations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AlertsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = "/api/v1/alerts";

    [Fact]
    public async Task Crud_FollowsTheLaravelContract()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var contact = await factory.AddContactAsync(world.Tenant, "Alert target");

        using var created = await client.PostAsJsonAsync(Path, new
        {
            title = " VAT due ",
            message = "Pay by Friday",
            severity = "warning",
            alertable_type = "contact",
            alertable_id = contact,
            starts_at = "2026-01-01T00:00:00Z",
            ends_at = "2026-12-31T00:00:00Z",
            is_active = true,
        });
        var createdBody = await created.ReadJsonAsync();
        var id = createdBody.GetProperty("data").GetProperty("id").GetString();
        using var fetched = await client.GetAsync(new Uri($"{Path}/{id}", UriKind.Relative));
        using var patched = await client.PatchAsJsonAsync($"{Path}/{id}", new { message = (string?)null, severity = "critical" });
        using var put = await client.PutAsJsonAsync($"{Path}/{id}", new { title = "Renamed", alertable_type = (string?)null, alertable_id = (string?)null });
        var putData = (await put.ReadJsonAsync()).GetProperty("data");
        using var deleted = await client.DeleteAsync(new Uri($"{Path}/{id}", UriKind.Relative));
        var deletedBody = await deleted.ReadJsonAsync();
        using var gone = await client.GetAsync(new Uri($"{Path}/{id}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{Path}/{id}", created.Headers.Location!.ToString(), StringComparison.Ordinal);
        Assert.True(createdBody.GetProperty("success").GetBoolean());
        Assert.False(string.IsNullOrWhiteSpace(createdBody.GetProperty("message").GetString()));
        var data = createdBody.GetProperty("data");
        Assert.Equal("VAT due", data.GetProperty("title").GetString());
        Assert.Equal(@"App\Models\Contact", data.GetProperty("alertable_type").GetString());
        Assert.Equal(contact.ToString(), data.GetProperty("alertable_id").GetString());
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(world.Owner.ToString(), data.GetProperty("created_by").GetString());
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
        Assert.Equal("Pay by Friday", (await fetched.ReadJsonAsync()).GetProperty("data").GetProperty("message").GetString());
        var patchedData = (await patched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, patched.StatusCode);
        Assert.Equal(JsonValueKind.Null, patchedData.GetProperty("message").ValueKind);
        Assert.Equal("critical", patchedData.GetProperty("severity").GetString());
        Assert.Equal("VAT due", patchedData.GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Renamed", putData.GetProperty("title").GetString());
        Assert.Equal(JsonValueKind.Null, putData.GetProperty("alertable_type").ValueKind);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, deletedBody.GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task UnknownAlerts_AreNotFound()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        var missing = $"{Path}/{Guid.CreateVersion7()}";

        using var show = await client.GetAsync(new Uri(missing, UriKind.Relative));
        using var update = await client.PatchAsJsonAsync(missing, new { title = "x" });
        using var delete = await client.DeleteAsync(new Uri(missing, UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task InvalidPayloads_AreValidationProblemsWithEveryField()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var missingTitle = await client.PostAsJsonAsync(Path, new { severity = "urgent", alertable_type = "customer" });
        using var wrongTypes = await client.PostAsJsonAsync(Path, new { title = 5, alertable_type = "contact", alertable_id = "nope", starts_at = "yesterday", is_active = "maybe", message = new string('m', 2001) });
        using var badWindow = await client.PostAsJsonAsync(Path, new { title = "ok", starts_at = "2026-02-01", ends_at = "2026-01-01" });
        using var malformed = await client.PostAsync(new Uri(Path, UriKind.Relative), new StringContent("{ nope", Encoding.UTF8, "application/json"));
        var missingErrors = (await missingTitle.ReadJsonAsync()).GetProperty("errors");
        var typeErrors = (await wrongTypes.ReadJsonAsync()).GetProperty("errors");
        var windowErrors = (await badWindow.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingTitle.StatusCode);
        Assert.True(missingErrors.TryGetProperty("title", out _));
        Assert.True(missingErrors.TryGetProperty("severity", out _));
        Assert.True(missingErrors.TryGetProperty("alertable_type", out _));
        Assert.True(missingErrors.TryGetProperty("alertable_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        foreach (var field in new[] { "title", "alertable_id", "starts_at", "is_active", "message" })
        {
            Assert.True(typeErrors.TryGetProperty(field, out _), field);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWindow.StatusCode);
        Assert.True(windowErrors.TryGetProperty("ends_at", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
    }

    [Fact]
    public async Task Index_SearchesFiltersPaginatesAndReturnsColumnValues()
    {
        var world = await SeedAsync();
        await AddAlertsAsync(world.Tenant, ("Quarterly VAT", AlertSeverity.Info), ("Stock count", AlertSeverity.Critical), ("Payroll", AlertSeverity.Warning));
        await AddAlertsAsync(world.Tenant, [.. Enumerable.Range(0, 6).Select(i => ("Filler " + i.ToString(System.Globalization.CultureInfo.InvariantCulture), AlertSeverity.Info))]);
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var search = await client.GetAsync(new Uri($"{Path}?search=vat", UriKind.Relative));
        using var severity = await client.GetAsync(new Uri($"{Path}?severity=critical", UriKind.Relative));
        using var gridFilter = await client.GetAsync(new Uri($"{Path}?filter[severity][]=warning", UriKind.Relative));
        using var clampedLow = await client.GetAsync(new Uri($"{Path}?per_page=1&page=2", UriKind.Relative));
        using var clampedHigh = await client.GetAsync(new Uri($"{Path}?per_page=1000", UriKind.Relative));
        using var sorted = await client.GetAsync(new Uri($"{Path}?sort_by=title&sort_dir=asc&per_page=100", UriKind.Relative));
        using var values = await client.GetAsync(new Uri($"{Path}?grid_values=severity", UriKind.Relative));
        var searchBody = await search.ReadJsonAsync();
        var lowMeta = (await clampedLow.ReadJsonAsync()).GetProperty("meta");
        var sortedTitles = Titles(await sorted.ReadJsonAsync());

        Assert.Equal(HttpStatusCode.OK, search.StatusCode);
        Assert.Equal(["Quarterly VAT"], Titles(searchBody));
        var meta = searchBody.GetProperty("meta");
        Assert.Equal(["current_page", "last_page", "per_page", "total"], meta.EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(15, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(["Stock count"], Titles(await severity.ReadJsonAsync()));
        Assert.Equal(["Payroll"], Titles(await gridFilter.ReadJsonAsync()));
        Assert.Equal(5, lowMeta.GetProperty("per_page").GetInt32());
        Assert.Equal(2, lowMeta.GetProperty("current_page").GetInt32());
        Assert.Equal(2, lowMeta.GetProperty("last_page").GetInt32());
        Assert.Equal(9, lowMeta.GetProperty("total").GetInt32());
        Assert.Equal(100, (await clampedHigh.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal([.. sortedTitles.Order(StringComparer.Ordinal)], sortedTitles);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal("severity", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Active_ReturnsAlertsInForceForTheTargetMostSevereFirst()
    {
        var world = await SeedAsync();
        var contact = Guid.CreateVersion7();
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var info = NewAlert(world.Tenant, "Global info", AlertSeverity.Info);
            var critical = NewAlert(world.Tenant, "Global critical", AlertSeverity.Critical);
            var attached = NewAlert(world.Tenant, "Contact warning", AlertSeverity.Warning);
            attached.AttachTo(AlertTargetTypes.Contact, contact);
            var other = NewAlert(world.Tenant, "Other contact", AlertSeverity.Critical);
            other.AttachTo(AlertTargetTypes.Contact, Guid.CreateVersion7());
            var disabled = NewAlert(world.Tenant, "Disabled", AlertSeverity.Critical);
            disabled.SetActive(isActive: false);
            var expired = NewAlert(world.Tenant, "Expired", AlertSeverity.Critical);
            expired.Schedule(DateTime.UtcNow.AddDays(-3), DateTime.UtcNow.AddDays(-1));
            var future = NewAlert(world.Tenant, "Future", AlertSeverity.Critical);
            future.Schedule(DateTime.UtcNow.AddDays(1), endsAt: null);
            ctx.Alerts.AddRange(info, critical, attached, other, disabled, expired, future);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var targeted = await client.GetAsync(new Uri($"{Path}/active?alertable_type=contact&alertable_id={contact}", UriKind.Relative));
        using var global = await client.GetAsync(new Uri($"{Path}/active", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, targeted.StatusCode);
        Assert.Equal(["Global critical", "Contact warning", "Global info"], Titles(await targeted.ReadJsonAsync()));
        Assert.Equal(["Global critical", "Global info"], Titles(await global.ReadJsonAsync()));
    }

    [Fact]
    public async Task OtherTenantsAlerts_AreInvisible()
    {
        var world = await SeedAsync();
        var foreignAlert = await factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = NewAlert(world.Foreign, "Foreign secret", AlertSeverity.Critical);
            ctx.Alerts.Add(alert);
            await ctx.SaveChangesAsync();
            return alert.Id;
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var list = await client.GetAsync(new Uri($"{Path}?search=secret", UriKind.Relative));
        using var active = await client.GetAsync(new Uri($"{Path}/active", UriKind.Relative));
        using var show = await client.GetAsync(new Uri($"{Path}/{foreignAlert}", UriKind.Relative));
        using var update = await client.PatchAsJsonAsync($"{Path}/{foreignAlert}", new { title = "Hijacked" });
        using var delete = await client.DeleteAsync(new Uri($"{Path}/{foreignAlert}", UriKind.Relative));

        Assert.Empty(Titles(await list.ReadJsonAsync()));
        Assert.DoesNotContain("Foreign secret", Titles(await active.ReadJsonAsync()));
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Authorization_RequiresAuthenticationAndTheInvoicingModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAsync(new Uri(Path, UriKind.Relative));
        using var deniedRead = await denied.GetAsync(new Uri(Path, UriKind.Relative));
        using var readerRead = await reader.GetAsync(new Uri(Path, UriKind.Relative));
        using var readerWrite = await reader.PostAsJsonAsync(Path, new { title = "Nope" });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
        Assert.Equal("module_access_denied", (await deniedRead.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PostAsJsonAsync(Path, new { title = "Cookie" });
        using var request = new HttpRequestMessage(HttpMethod.Post, Path) { Content = JsonContent.Create(new { title = "Cookie" }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.Created, withToken.StatusCode);
    }

    [Fact]
    public async Task Create_WithIdempotencyKey_Replays()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var first = await PostIdempotentAsync(client, "alert-key-1");
        using var replay = await PostIdempotentAsync(client, "alert-key-1");
        using var list = await client.GetAsync(new Uri($"{Path}?search=Idempotent", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Single(Titles(await list.ReadJsonAsync()));
    }

    private static Task<HttpResponseMessage> PostIdempotentAsync(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Path) { Content = JsonContent.Create(new { title = "Idempotent alert" }) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static string[] Titles(JsonElement body) =>
        [.. body.GetProperty("data").EnumerateArray().Select(a => a.GetProperty("title").GetString() ?? string.Empty)];

    private static Alert NewAlert(Guid tenant, string title, string severity)
    {
        var alert = new Alert(title);
        alert.AssignTenant(tenant);
        alert.ChangeSeverity(severity);
        return alert;
    }

    private Task<int> AddAlertsAsync(Guid tenant, params (string Title, string Severity)[] alerts) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.Alerts.AddRange(alerts.Select(a => NewAlert(tenant, a.Title, a.Severity)));
            return await ctx.SaveChangesAsync();
        });

    private Task<World> SeedAsync()
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Alerts " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Foreign alerts " + suffix);
            var owner = await TestData.AddUserAsync(ctx, $"alerts-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"alerts-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"alerts-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:invoicing");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            return new World(tenant.Id, foreign.Id, owner.Id, owner.Email!, denied.Email!, reader.Email!);
        });
    }

    private sealed record World(Guid Tenant, Guid Foreign, Guid Owner, string OwnerEmail, string DeniedEmail, string ReaderEmail);
}
