// <copyright file="IntegrationsWebhooksTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Outbound webhooks over HTTP with a transport that calls nothing.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntegrationsWebhooksTests(WebhooksFactory factory) : IClassFixture<WebhooksFactory>
{
    private const string Endpoints = "/api/v1/integrations/webhook-endpoints";

    private const string Deliveries = "/api/v1/integrations/webhook-deliveries";

    private const string Url = "https://hooks.example.com/in";

    /// <summary>The secret is shown once, stored protected, rotated, and the endpoint disabled, enabled and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lifecycle_SecretIsShownOnceAndStoredProtected()
    {
        var world = await factory.SeedCatalogWorldAsync("HookLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var created = await owner.CreateAsync(Endpoints, Body());
        var id = created.GetProperty("id").GetGuid();
        var secret = created.GetProperty("secret").GetString()!;
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.WebhookEndpoints.IgnoreQueryFilters().SingleAsync(e => e.Id == id));
        using var shownResponse = await owner.GetAtAsync($"{Endpoints}/{id}");
        var shown = await shownResponse.DataAsync();
        using var updatedResponse = await owner.PutJsonAsync($"{Endpoints}/{id}", new { name = "Renamed", description = "d" });
        var updated = await updatedResponse.DataAsync();
        using var rotatedResponse = await owner.PostJsonAsync($"{Endpoints}/{id}/rotate-secret", new { overlap_hours = 1 });
        var rotated = await rotatedResponse.DataAsync();
        using var disabledResponse = await owner.PostJsonAsync($"{Endpoints}/{id}/disable", new { });
        var disabled = await disabledResponse.DataAsync();
        using var enabledResponse = await owner.PostJsonAsync($"{Endpoints}/{id}/enable", new { });
        var enabled = await enabledResponse.DataAsync();
        using var listResponse = await owner.GetAtAsync(Endpoints);
        var list = await listResponse.DataAsync();
        using var deleted = await owner.DeleteAtAsync($"{Endpoints}/{id}");
        using var gone = await owner.GetAtAsync($"{Endpoints}/{id}");

        Assert.StartsWith(WebhookPolicy.SecretPrefix, secret, StringComparison.Ordinal);
        Assert.DoesNotContain(secret, stored.ProtectedSecret, StringComparison.Ordinal);
        Assert.Equal(secret[^4..], stored.SecretHint);
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("secret").ValueKind);
        Assert.Equal("Renamed", updated.GetProperty("name").GetString());
        Assert.NotEqual(secret, rotated.GetProperty("secret").GetString());
        Assert.NotEqual(JsonValueKind.Null, rotated.GetProperty("previous_secret_expires_at").ValueKind);
        Assert.Equal("disabled", disabled.GetProperty("status").GetString());
        Assert.Equal("active", enabled.GetProperty("status").GetString());
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Unsafe URLs, unknown events and bad filters are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Validation_RefusesUnsafeInput()
    {
        var world = await factory.SeedCatalogWorldAsync("HookBad");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        foreach (var url in (string[])["http://hooks.example.com/", "https://a:b@hooks.example.com/", "https://hooks.example.com:22/", "https://db.internal/", "nope"])
        {
            using var refused = await owner.PostJsonAsync(Endpoints, Body(url));
            Assert.True((await refused.ReadJsonAsync()).HasError("url"), url);
        }

        using var unknown = await owner.PostJsonAsync(Endpoints, new { name = "x", url = Url, events = new[] { "nope" } });
        using var empty = await owner.PostJsonAsync(Endpoints, new { url = Url, events = Array.Empty<string>() });
        using var filter = await owner.GetAtAsync($"{Deliveries}?status=lost");
        using var catalogue = await owner.GetAtAsync("/api/v1/integrations/webhook-events");

        Assert.True((await unknown.ReadJsonAsync()).HasError("events.0"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, filter.StatusCode);
        Assert.Equal(WebhookEventCatalog.All.Count, (await catalogue.DataAsync()).GetProperty("events").GetArrayLength());
    }

    /// <summary>A retried creation makes one endpoint and the idempotency store never holds the secret.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Idempotency_ReplaysWithoutTheSecret()
    {
        var world = await factory.SeedCatalogWorldAsync("HookIdem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var firstResponse = await owner.PostIdempotentAsync(Endpoints, Body(), key);
        var first = await firstResponse.DataAsync(HttpStatusCode.Created);
        using var secondResponse = await owner.PostIdempotentAsync(Endpoints, Body(), key);
        var second = await secondResponse.DataAsync(HttpStatusCode.Created);
        var records = await factory.InGlobalScopeAsync(ctx => ctx.Set<IdempotencyRecord>().IgnoreQueryFilters().Where(r => r.Key == key).ToListAsync());

        Assert.Equal(first.GetProperty("id").GetGuid(), second.GetProperty("id").GetGuid());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("secret").ValueKind);
        Assert.DoesNotContain(first.GetProperty("secret").GetString()!, Assert.Single(records).ResponseBody, StringComparison.Ordinal);
    }

    /// <summary>Another tenant sees nothing and readers and strangers cannot change anything.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Access_RolesAndTenants()
    {
        var world = await factory.SeedCatalogWorldAsync("HookRole");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "HookStranger", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = (await owner.CreateAsync(Endpoints, Body())).GetProperty("id").GetGuid();
        using var pinged = await owner.PostJsonAsync($"{Endpoints}/{id}/test", new { });
        var deliveryId = (await pinged.DataAsync()).GetProperty("id").GetGuid();

        using var foreignListResponse = await stranger.GetAtAsync(Endpoints);
        var foreignList = await foreignListResponse.DataAsync();
        using var foreignLogResponse = await stranger.GetAtAsync(Deliveries);
        var foreignLog = await foreignLogResponse.DataAsync();
        using var foreignShow = await stranger.GetAtAsync($"{Endpoints}/{id}");
        using var foreignRotate = await stranger.PostJsonAsync($"{Endpoints}/{id}/rotate-secret", new { });
        using var foreignTest = await stranger.PostJsonAsync($"{Endpoints}/{id}/test", new { });
        using var foreignDelete = await stranger.DeleteAtAsync($"{Endpoints}/{id}");
        using var foreignDelivery = await stranger.GetAtAsync($"{Deliveries}/{deliveryId}");
        using var foreignRedeliver = await stranger.PostJsonAsync($"{Deliveries}/{deliveryId}/redeliver", new { });
        using var readerList = await reader.GetAtAsync(Endpoints);
        using var signedOut = await anonymous.GetAtAsync(Endpoints);

        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.Equal(0, foreignLog.GetArrayLength());
        Assert.All(
            new[] { foreignShow, foreignRotate, foreignTest, foreignDelete, foreignDelivery, foreignRedeliver },
            response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal(HttpStatusCode.Forbidden, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, signedOut.StatusCode);
    }

    /// <summary>A ping is signed with both secrets during the overlap and is recorded with its attempt.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ping_IsSignedAndLogged()
    {
        var world = await factory.SeedCatalogWorldAsync("HookPing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var created = await owner.CreateAsync(Endpoints, Body("https://ping.example.com/in"));
        var id = created.GetProperty("id").GetGuid();
        var old = created.GetProperty("secret").GetString()!;
        using var rotatedResponse = await owner.PostJsonAsync($"{Endpoints}/{id}/rotate-secret", new { });
        var current = (await rotatedResponse.DataAsync()).GetProperty("secret").GetString()!;

        using var response = await owner.PostJsonAsync($"{Endpoints}/{id}/test", new { });
        var delivery = await response.DataAsync();
        var post = factory.Transport.Posts.Single(p => string.Equals(p.Url.Host, "ping.example.com", StringComparison.Ordinal));
        var signed = $"{post.Headers["X-Webhook-Timestamp"]}.{post.Body}";

        Assert.Equal("succeeded", delivery.GetProperty("status").GetString());
        Assert.Equal(1, delivery.GetProperty("attempt_log").GetArrayLength());
        Assert.Equal(WebhookPolicy.PingEvent, delivery.GetProperty("payload").GetProperty("type").GetString());
        Assert.Contains("v1=" + Hmac(signed, current), post.Headers[WebhookSigner.SignatureHeader], StringComparison.Ordinal);
        Assert.Contains("v1=" + Hmac(signed, old), post.Headers[WebhookSigner.SignatureHeader], StringComparison.Ordinal);
        Assert.Contains("sha256=" + Hmac(post.Body, current), post.Headers[WebhookSigner.PlainSignatureHeader], StringComparison.Ordinal);
    }

    /// <summary>An event reaches only the subscribers of its tenant; failures retry, die and can be redelivered.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Events_AreDeliveredRetriedAndRedelivered()
    {
        var world = await factory.SeedCatalogWorldAsync("HookEvent");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "HookOther", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        var id = (await owner.CreateAsync(Endpoints, Body())).GetProperty("id").GetGuid();
        _ = await stranger.CreateAsync(Endpoints, Body());
        var invoice = Guid.NewGuid();
        var runner = factory.Services.GetRequiredService<WebhookDeliveryRunner>();

        await PublishAsync(world.Tenant, invoice);
        factory.Transport.Answer = new WebhookResponse(500, "boom", Error: null, DurationMs: 1);
        _ = await runner.RunAsync(CancellationToken.None);
        var first = await StoredAsync(id);
        for (var attempt = 1; attempt < WebhookPolicy.MaxAttempts; attempt++)
        {
            await MakeDueAsync(first.Id);
            _ = await runner.RunAsync(CancellationToken.None);
        }

        var dead = await StoredAsync(id);
        factory.Transport.Answer = new WebhookResponse(200, Excerpt: null, Error: null, DurationMs: 1);
        using var redelivered = await owner.PostJsonAsync($"{Deliveries}/{first.Id}/redeliver", new { });
        using var tooSoon = await owner.PostJsonAsync($"{Deliveries}/{first.Id}/redeliver", new { });
        _ = await runner.RunAsync(CancellationToken.None);
        var done = await StoredAsync(id);
        var total = await factory.InGlobalScopeAsync(ctx => ctx.WebhookDeliveries.IgnoreQueryFilters().CountAsync(d => d.TenantId == world.Tenant && d.EventName == AcademyErpEvents.InvoicePosted));
        using var filtered = await owner.GetAtAsync($"{Deliveries}?endpoint_id={id}&status=succeeded&event_name={AcademyErpEvents.InvoicePosted}");

        Assert.Equal(WebhookDeliveryStatuses.Retrying, first.Status);
        Assert.Equal(1, first.Attempts);
        Assert.Equal(WebhookDeliveryStatuses.Dead, dead.Status);
        Assert.Equal(WebhookPolicy.MaxAttempts, dead.Attempts);
        Assert.Equal(HttpStatusCode.Accepted, redelivered.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooSoon.StatusCode);
        Assert.Equal(WebhookDeliveryStatuses.Succeeded, done.Status);
        Assert.Equal(first.IdempotencyKey, done.IdempotencyKey);
        Assert.Contains(invoice.ToString(), done.Payload, StringComparison.Ordinal);
        Assert.Equal(1, total);
        Assert.Equal(1, (await filtered.DataAsync()).GetArrayLength());
    }

    /// <summary>Too many consecutive failures disable the endpoint and the retention removes old deliveries.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Failures_DisableTheEndpointAndOldDeliveriesArePurged()
    {
        var world = await factory.SeedCatalogWorldAsync("HookAuto");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await owner.CreateAsync(Endpoints, Body())).GetProperty("id").GetGuid();
        await PublishAsync(world.Tenant, Guid.NewGuid());
        await PublishAsync(world.Tenant, Guid.NewGuid());
        _ = await factory.InGlobalScopeAsync(ctx => ctx.WebhookEndpoints.IgnoreQueryFilters().Where(e => e.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.ConsecutiveFailures, WebhookPolicy.AutoDisableAfterFailures - 1)));
        factory.Transport.Answer = new WebhookResponse(StatusCode: null, Excerpt: null, "The endpoint could not be reached.", DurationMs: 1);
        var runner = factory.Services.GetRequiredService<WebhookDeliveryRunner>();

        _ = await runner.RunAsync(CancellationToken.None);
        var endpoint = await factory.InGlobalScopeAsync(ctx => ctx.WebhookEndpoints.IgnoreQueryFilters().SingleAsync(e => e.Id == id));
        var statuses = await factory.InGlobalScopeAsync(ctx => ctx.WebhookDeliveries.IgnoreQueryFilters().Where(d => d.WebhookEndpointId == id).Select(d => d.Status).ToListAsync());
        _ = await factory.InGlobalScopeAsync(ctx => ctx.WebhookDeliveries.IgnoreQueryFilters().Where(d => d.WebhookEndpointId == id)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.UpdatedAt, DateTime.UtcNow.AddDays(-WebhookPolicy.DeadRetentionDays - 1))));
        _ = await runner.RunAsync(CancellationToken.None);
        using var after = await owner.GetAtAsync($"{Deliveries}?endpoint_id={id}");
        factory.Transport.Answer = new WebhookResponse(200, "ok", Error: null, DurationMs: 3);

        Assert.Equal(WebhookEndpointStatuses.Disabled, endpoint.Status);
        Assert.Equal([WebhookDeliveryStatuses.Dead, WebhookDeliveryStatuses.Dead], statuses);
        Assert.Equal(0, (await after.DataAsync()).GetArrayLength());
    }

    private static object Body(string url = Url) => new { name = "Shop", url, events = new[] { AcademyErpEvents.InvoicePosted } };

    private static string Hmac(string text, string secret) =>
        Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(text)));

    private async Task PublishAsync(Guid tenant, Guid invoice)
    {
        var scope = factory.Services.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(tenant);
            await scope.ServiceProvider.GetRequiredService<IAcademyErpEventPublisher>().PublishAsync(
                AcademyErpEvents.InvoicePosted,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice, ["contact_id"] = Guid.NewGuid() },
                CancellationToken.None);
        }
    }

    private Task<WebhookDelivery> StoredAsync(Guid endpoint) =>
        factory.InGlobalScopeAsync(ctx => ctx.WebhookDeliveries.IgnoreQueryFilters().AsNoTracking().SingleAsync(d => d.WebhookEndpointId == endpoint));

    private Task<int> MakeDueAsync(Guid delivery) =>
        factory.InGlobalScopeAsync(ctx => ctx.WebhookDeliveries.IgnoreQueryFilters().Where(d => d.Id == delivery)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.NextAttemptAt, DateTime.UtcNow.AddSeconds(-1))));
}
