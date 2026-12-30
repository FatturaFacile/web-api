// <copyright file="PlatformNotificationsApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Inbox, preferences, settings, live channel and Telegram link over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class PlatformNotificationsApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/platform/notifications";

    /// <summary>The inbox is read, marked, archived and emptied by its owner only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Inbox_IsPrivateToItsUserAndCompany()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifInbox");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "notif-foreign", TenantRoles.Owner);
        var ids = await SeedAsync(world.Tenant, world.Owner, 4);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "notif-inbox", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();

        using var listed = await owner.GetAtAsync($"{Root}?per_page=2");
        using var invalidPage = await owner.GetAtAsync($"{Root}?per_page=101");
        using var unauthenticated = await anonymous.GetAsync(new Uri(Root, UriKind.Relative));
        using var others = await member.GetAtAsync(Root);
        using var elsewhere = await foreign.PostJsonAsync($"{Root}/{ids[0]}/read", new { });
        using var colleague = await member.DeleteAtAsync($"{Root}/{ids[0]}");
        using var read = await owner.PostJsonAsync($"{Root}/{ids[0]}/read", new { });
        using var bulk = await owner.PostJsonAsync($"{Root}/read-bulk", new { ids = new[] { ids[0], ids[1] } });
        using var emptyBulk = await owner.PostJsonAsync($"{Root}/read-bulk", new { ids = Array.Empty<Guid>() });
        using var archived = await owner.PostJsonAsync($"{Root}/{ids[1]}/archive", new { });
        using var deleted = await owner.DeleteAtAsync($"{Root}/{ids[2]}");
        using var again = await owner.DeleteAtAsync($"{Root}/{ids[2]}");
        using var before = await owner.GetAtAsync($"{Root}/unread-count");
        using var all = await owner.PostJsonAsync($"{Root}/read-all", new { });
        using var unread = await owner.GetAtAsync($"{Root}?unread=1");

        Assert.Equal(2, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidPage.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(0, (await others.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, elsewhere.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, colleague.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(1, (await bulk.DataAsync()).GetProperty("marked").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyBulk.StatusCode);
        Assert.Equal(HttpStatusCode.OK, archived.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(1, (await before.DataAsync()).GetProperty("unread_count").GetInt32());
        Assert.Equal(1, (await all.DataAsync()).GetProperty("marked").GetInt32());
        Assert.Equal(0, (await unread.DataAsync()).GetArrayLength());
    }

    /// <summary>Preferences and do-not-disturb settings change only what is sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PreferencesAndSettings_AreSavedPartially()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifPrefs");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "notif-settings", TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var saved = await member.PutJsonAsync($"{Root}/preferences", new { preferences = new[] { new { channel = "mail", category = "billing", enabled = false } } });
        using var invalid = await member.PutJsonAsync($"{Root}/preferences", new { preferences = new[] { new { channel = "fax", category = "billing", enabled = false } } });
        using var matrix = await member.GetAtAsync($"{Root}/preferences");
        using var settings = await member.PutJsonAsync($"{Root}/settings", new { quiet_hours_enabled = true, whatsapp_number = "+41791234567" });
        using var partial = await member.PutJsonAsync($"{Root}/settings", new { quiet_start = "21:30" });
        using var badZone = await member.PutJsonAsync($"{Root}/settings", new { timezone = "Mars/Olympus", muted_until = "2000-01-01T00:00:00Z" });
        using var current = await member.GetAtAsync($"{Root}/settings");
        using var realtime = await member.GetAtAsync($"{Root}/realtime");

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var cells = (await matrix.DataAsync()).GetProperty("preferences").EnumerateArray().ToList();
        Assert.Equal(30, cells.Count);
        Assert.Single(cells, c => !c.GetProperty("enabled").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, settings.StatusCode);
        Assert.Equal(HttpStatusCode.OK, partial.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badZone.StatusCode);
        var data = await current.DataAsync();
        Assert.Equal("21:30", data.GetProperty("quiet_start").GetString());
        Assert.Equal("+41791234567", data.GetProperty("whatsapp_number").GetString());
        Assert.True(data.GetProperty("quiet_hours_enabled").GetBoolean());
        Assert.Equal("NotificationsChanged", (await realtime.DataAsync()).GetProperty("event").GetString());
    }

    /// <summary>Without a bot linking conflicts; with one the webhook links the chat of the pending token.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Telegram_LinkWebhookAndUnlink()
    {
        var world = await factory.SeedCatalogWorldAsync("NotifChat");
        using var plain = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var unconfigured = await plain.PostJsonAsync($"{Root}/channels/telegram/link", new { });
        await using var host = factory.WithWebHostBuilder(builder =>
        {
            _ = builder.UseSetting("PlatformNotifications:Telegram:BotUsername", "ff_test_bot");
            _ = builder.UseSetting("PlatformNotifications:Telegram:WebhookSecret", "hook-secret");
        });
        using var owner = host.CreateClient();
        owner.BaseAddress = new Uri("https://localhost");
        _ = await owner.AuthorizeAsync(world.OwnerEmail);
        using var bot = host.CreateClient();
        bot.BaseAddress = new Uri("https://localhost");

        using var link = await owner.PostJsonAsync($"{Root}/channels/telegram/link", new { });
        var url = (await link.DataAsync()).GetProperty("url").GetString()!;
        var update = new { message = new { text = "/start " + url[(url.IndexOf('=', StringComparison.Ordinal) + 1)..], chat = new { id = 4242 } } };
        using var wrongSecret = await bot.PostJsonAsync("/api/v1/platform/telegram/webhook/nope", update);
        using var handled = await bot.PostJsonAsync("/api/v1/platform/telegram/webhook/hook-secret", update);
        using var linked = await owner.GetAtAsync($"{Root}/settings");
        using var unlinked = await owner.DeleteAtAsync($"{Root}/channels/telegram");
        using var after = await owner.GetAtAsync($"{Root}/settings");

        Assert.Equal(HttpStatusCode.Conflict, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongSecret.StatusCode);
        Assert.Equal(HttpStatusCode.OK, handled.StatusCode);
        Assert.True((await linked.DataAsync()).GetProperty("telegram_linked").GetBoolean());
        Assert.Equal(HttpStatusCode.NoContent, unlinked.StatusCode);
        Assert.False((await after.DataAsync()).GetProperty("telegram_linked").GetBoolean());
    }

    private Task<List<Guid>> SeedAsync(Guid tenant, Guid user, int count) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var rows = Enumerable.Range(1, count)
                .Select(i => new UserNotification { UserId = user, Type = "test", Category = "general", Title = string.Create(CultureInfo.InvariantCulture, $"Notice {i}") })
                .ToList();
            rows.ForEach(r => r.AssignTenant(tenant));
            context.AddRange(rows);
            _ = await context.SaveChangesAsync();
            return await context.UserNotifications.IgnoreQueryFilters().Where(n => n.TenantId == tenant && n.UserId == user).OrderBy(n => n.Id).Select(n => n.Id).ToListAsync();
        });
}
