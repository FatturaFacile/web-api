// <copyright file="PlatformWebhooksApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Notification webhooks and the webhook channel of the dispatcher over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class PlatformWebhooksApiTests(WebhooksFactory factory) : IClassFixture<WebhooksFactory>
{
    private const string Root = "/api/v1/platform/notifications/webhooks";

    private const string Secret = "0123456789abcdef-secret";

    /// <summary>Owners manage webhooks, the secret is shown once and unsafe addresses are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhooks_AreManagedByAdministratorsOnly()
    {
        var world = await factory.SeedCatalogWorldAsync("HookCrud");
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "hook-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var body = new { name = "Chat", url = "https://hooks.example.com/in" };

        using var unauthenticated = await anonymous.GetAsync(new Uri(Root, UriKind.Relative));
        using var forbidden = await reader.GetAtAsync(Root);
        using var forbiddenStore = await reader.PostJsonAsync(Root, body);
        using var invalid = await owner.PostJsonAsync(Root, new { name = string.Empty, url = string.Empty, timeout_seconds = 99, secret = "short" });
        using var plain = await owner.PostJsonAsync(Root, new { name = "Chat", url = "http://hooks.example.com/in" });
        using var internalHost = await owner.PostJsonAsync(Root, new { name = "Chat", url = "https://service.internal/in" });
        using var created = await owner.PostJsonAsync(Root, body);
        var data = await created.DataAsync(HttpStatusCode.Created);
        var id = data.GetProperty("id").GetGuid();
        using var listed = await owner.GetAtAsync(Root);
        using var hiddenUpdate = await foreign.PutJsonAsync($"{Root}/{id}", new { name = "Stolen" });
        using var hiddenTest = await foreign.PostJsonAsync($"{Root}/{id}/test", new { });
        using var hiddenDelete = await foreign.DeleteAtAsync($"{Root}/{id}");
        using var unsafeUpdate = await owner.PutJsonAsync($"{Root}/{id}", new { url = "https://service.internal/in" });
        using var updated = await owner.PutJsonAsync($"{Root}/{id}", new { name = "Ops", event_keys = new[] { "collaboration.mention" }, is_active = false });
        using var deleted = await owner.DeleteAtAsync($"{Root}/{id}");
        using var gone = await owner.DeleteAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenStore.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, plain.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, internalHost.StatusCode);
        Assert.Equal(40, data.GetProperty("secret").GetString()!.Length);
        Assert.Equal("*", data.GetProperty("event_keys")[0].GetString());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, (await listed.DataAsync())[0].GetProperty("secret").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, hiddenUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenTest.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hiddenDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsafeUpdate.StatusCode);
        Assert.Equal("Ops", (await updated.DataAsync()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>A test post is signed with HMAC-SHA256 and a refused one answers 502.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Test_PostsASignedEvent()
    {
        var world = await factory.SeedCatalogWorldAsync("HookTest");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await owner.PostJsonAsync(Root, new { name = "Chat", url = "https://hooks.example.com/test", secret = Secret });
        var id = (await created.DataAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid();

        using var ok = await owner.PostJsonAsync($"{Root}/{id}/test", new { });
        var (_, sent, headers) = factory.Transport.Posts.Last(p => string.Equals(p.Url.AbsolutePath, "/test", StringComparison.Ordinal));
        factory.Transport.Answer = new(500, "boom", Error: null, DurationMs: 1);
        using var failed = await owner.PostJsonAsync($"{Root}/{id}/test", new { });
        factory.Transport.Answer = new(200, "ok", Error: null, DurationMs: 1);

        var expected = "sha256=" + Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(Secret), Encoding.UTF8.GetBytes(sent)));
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
        Assert.Equal(expected, headers["X-FatturaFacile-Signature"]);
        Assert.Equal("platform.webhook.test", headers["X-FatturaFacile-Event"]);
        Assert.Equal(HttpStatusCode.BadGateway, failed.StatusCode);
    }

    /// <summary>A notification is posted to the active webhooks of its recipient that subscribe to the event.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dispatcher_PostsToTheWebhooksOfTheRecipient()
    {
        var world = await factory.SeedCatalogWorldAsync("HookDispatch");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var protector = factory.Services.GetRequiredService<ISecretProtector>();
        var (contact, colleague) = await factory.InGlobalScopeAsync(async context =>
        {
            var row = new Contact(ContactTypes.Customer, "CH");
            row.SetLegalProfile(legalType: null, "Hooked AG", firstName: null, lastName: null);
            row.AssignTenant(world.Tenant);
            context.Add(row);
            var recipient = (await context.Users.SingleAsync(u => u.Email == world.ReaderEmail)).Id;
            context.AddRange(
                Hook(world.Tenant, recipient, "https://hooks.example.com/mine", "[\"*\"]", protector),
                Hook(world.Tenant, recipient, "https://hooks.example.com/other-event", "[\"billing.invoice_issued\"]", protector),
                Hook(world.Tenant, world.Owner, "https://hooks.example.com/not-the-recipient", "[\"*\"]", protector));
            _ = await context.SaveChangesAsync();
            return (row.Id, recipient);
        });

        using var created = await owner.PostJsonAsync($"/api/v1/collaboration/records/contact/{contact}/comments", new { body = "Please check", mentions = new[] { colleague } });
        var deliveries = await factory.InGlobalScopeAsync(context => context.NotificationDeliveries.IgnoreQueryFilters()
            .Where(d => d.TenantId == world.Tenant && d.Channel == "webhook").ToListAsync());

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("sent", Assert.Single(deliveries).Status);
        Assert.Contains(factory.Transport.Posts, p => string.Equals(p.Url.AbsolutePath, "/mine", StringComparison.Ordinal));
        Assert.DoesNotContain(factory.Transport.Posts, p => string.Equals(p.Url.AbsolutePath, "/other-event", StringComparison.Ordinal) || string.Equals(p.Url.AbsolutePath, "/not-the-recipient", StringComparison.Ordinal));
    }

    private static NotificationWebhook Hook(Guid tenant, Guid user, string url, string events, ISecretProtector protector)
    {
        var hook = new NotificationWebhook
        {
            UserId = user,
            Name = "Hook",
            Url = url,
            EventKeysJson = events,
            ProtectedSecret = protector.Protect(Secret),
        };
        hook.AssignTenant(tenant);
        return hook;
    }
}
