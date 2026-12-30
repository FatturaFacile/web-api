// <copyright file="PlatformNotificationCenterApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Api.PlatformNotifications;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Devices, delivery register, e-mail templates, branding, alert rules and the background work over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class PlatformNotificationCenterApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/platform/notifications";

    private const string Rules = "/api/v1/platform/notification-alert-rules";

    /// <summary>A token moves to the last user who registers it and only its owner removes it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Devices_BelongToTheirUser()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifDevices");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "notif-device", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var anonymous = factory.CreateClient();

        using var first = await owner.PostJsonAsync($"{Root}/devices", new { platform = "ios", token = "token-devices", name = "Phone" });
        using var invalid = await owner.PostJsonAsync($"{Root}/devices", new { platform = "fax", token = string.Empty });
        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Root}/devices", UriKind.Relative));
        var id = (await first.DataAsync()).GetProperty("id").GetGuid();
        using var moved = await member.PostJsonAsync($"{Root}/devices", new { platform = "android", token = "token-devices" });
        using var ownerList = await owner.GetAtAsync($"{Root}/devices");
        using var foreignDelete = await owner.DeleteAtAsync($"{Root}/devices/{id}");
        using var removed = await member.DeleteAtAsync($"{Root}/devices/{id}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Created, moved.StatusCode);
        Assert.Equal(0, (await ownerList.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
    }

    /// <summary>Held messages leave when due, failed ones can be retried and reading the entry opens them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Deliveries_AreFlushedRetriedAndOpened()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifSend");
        var entry = new UserNotification { UserId = world.Owner, Type = "test", Category = "general", Title = "Notice" };
        entry.AssignTenant(world.Tenant);
        var held = Delivery(world.Tenant, world.Owner, "mail", NotificationDeliveryStatuses.Queued, entry.Id);
        var failed = Delivery(world.Tenant, world.Owner, "telegram", NotificationDeliveryStatuses.Failed, notification: null);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            context.AddRange(entry, held, failed);
            return await context.SaveChangesAsync();
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "notif-delivery", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        await factory.Services.GetRequiredService<NotificationWorker>().FlushAsync(CancellationToken.None);
        using var sent = await owner.GetAtAsync($"{Root}/deliveries?status=sent");
        using var invalid = await owner.GetAtAsync($"{Root}/deliveries?status=lost");
        using var others = await member.GetAtAsync($"{Root}/deliveries");
        using var colleague = await member.PostJsonAsync($"{Root}/deliveries/{failed.Id}/retry", new { });
        using var notFailed = await owner.PostJsonAsync($"{Root}/deliveries/{held.Id}/retry", new { });
        using var retried = await owner.PostJsonAsync($"{Root}/deliveries/{failed.Id}/retry", new { });
        using var read = await owner.PostJsonAsync($"{Root}/{entry.Id}/read", new { });
        using var opened = await owner.GetAtAsync($"{Root}/deliveries?status=opened");

        Assert.Equal(1, (await sent.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(0, (await others.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, colleague.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notFailed.StatusCode);
        Assert.Equal("failed", (await retried.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(1, (await opened.DataAsync()).GetArrayLength());
    }

    /// <summary>Administrators copy a default template, preview and test it and set the branding; members cannot.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TemplatesAndBranding_AreForAdministrators()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifTemplates");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "notif-tpl", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);

        using var listed = await owner.GetAtAsync($"{Root}/templates?event_key=billing.invoice_issued&locale=en");
        var id = (await listed.DataAsync())[0].GetProperty("id").GetGuid();
        using var forbidden = await reader.GetAtAsync($"{Root}/templates");
        using var invalid = await owner.PutJsonAsync($"{Root}/templates/{id}", new { subject = string.Empty, body_html = "<p></p>" });
        using var saved = await owner.PutJsonAsync($"{Root}/templates/{id}", new { subject = "Mine {{ title }}", body_html = "<p>{{ message }}</p>" });
        var copy = (await saved.DataAsync()).GetProperty("id").GetGuid();
        using var hidden = await foreign.PostJsonAsync($"{Root}/templates/{copy}/preview", new { });
        using var preview = await owner.PostJsonAsync($"{Root}/templates/{copy}/preview", new { variables = new { title = "42" } });
        using var test = await owner.PostJsonAsync($"{Root}/templates/{copy}/test-send", new { email = "test@example.com" });
        using var badColor = await owner.PutJsonAsync($"{Root}/branding", new { primary_color = "red", secondary_color = "#000000" });
        using var branding = await owner.PutJsonAsync($"{Root}/branding", new { primary_color = "#112233", secondary_color = "#000000", footer_text = "ACME" });
        using var current = await owner.GetAtAsync($"{Root}/branding");
        using var elsewhere = await foreign.GetAtAsync($"{Root}/branding");
        using var readerBranding = await reader.PutJsonAsync($"{Root}/branding", new { primary_color = "#112233", secondary_color = "#000000" });

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.NotEqual(id, copy);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("Mine 42", (await preview.DataAsync()).GetProperty("subject").GetString());
        Assert.Equal(HttpStatusCode.OK, test.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badColor.StatusCode);
        Assert.Equal(HttpStatusCode.OK, branding.StatusCode);
        Assert.Equal("ACME", (await current.DataAsync()).GetProperty("footer_text").GetString());
        Assert.Equal(NotificationBrandingSetting.DefaultPrimaryColor, (await elsewhere.DataAsync()).GetProperty("primary_color").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readerBranding.StatusCode);
    }

    /// <summary>A rule is validated, isolated per company and notifies once while it stays crossed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AlertRules_AreManagedAndRaiseOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifRules");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "notif-rules", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        var rule = new { name = "Open", metric = "open_invoices_total", threshold = 0, category = "billing" };

        using var forbidden = await reader.PostJsonAsync(Rules, rule);
        using var invalid = await owner.PostJsonAsync(Rules, new { name = string.Empty, metric = "weather", threshold = -1 });
        using var stranger = await owner.PostJsonAsync(Rules, new { name = "x", metric = "sdi_rejected_count", threshold = 1, recipient_user_ids = new[] { Guid.NewGuid() } });
        using var created = await owner.PostJsonAsync(Rules, rule);
        var id = (await created.DataAsync()).GetProperty("id").GetGuid();
        using var hidden = await foreign.PutJsonAsync($"{Rules}/{id}", rule);
        using var updated = await owner.PutJsonAsync($"{Rules}/{id}", new { name = "Changed", metric = "open_invoices_total", threshold = 10 });
        using var listed = await owner.GetAtAsync(Rules);
        var worker = factory.Services.GetRequiredService<NotificationWorker>();
        await worker.EvaluateAlertsAsync(CancellationToken.None);
        using var deleted = await owner.DeleteAtAsync($"{Rules}/{id}");
        using var again = await owner.DeleteAtAsync($"{Rules}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(1, (await listed.DataAsync()).GetProperty("rules").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    private static NotificationDelivery Delivery(Guid tenant, Guid user, string channel, string status, Guid? notification)
    {
        var delivery = new NotificationDelivery
        {
            UserId = user,
            NotificationId = notification,
            EventKey = "test",
            Category = "general",
            Channel = channel,
            Title = "Notice",
            Status = status,
            DueAt = DateTime.UtcNow.AddMinutes(-1),
        };
        delivery.AssignTenant(tenant);
        return delivery;
    }
}
