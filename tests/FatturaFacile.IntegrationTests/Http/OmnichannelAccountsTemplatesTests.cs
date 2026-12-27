// <copyright file="OmnichannelAccountsTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The messaging account and template routes.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OmnichannelAccountsTemplatesTests(OmnichannelFactory factory) : IClassFixture<OmnichannelFactory>
{
    private const string Accounts = "/api/v1/omnichannel/accounts";

    private const string Templates = "/api/v1/omnichannel/templates";

    private const string Token = "123456:bot-token";

    /// <summary>An account is stored with protected secrets, gets the standard templates and only managers see it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Account_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniAccounts");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var created = await owner.CreateAsync(Accounts, Telegram("Bot A"));
        var second = await owner.CreateAsync(Accounts, Telegram("Bot B"));
        var id = created.Id();
        using var renamed = await owner.PutJsonAsync($"{Accounts}/{id}", new { display_name = "Bot Z", credentials = new { bot_token = string.Empty } });
        using var listed = await owner.GetAtAsync($"{Accounts}?channel_type=telegram_bot&is_active=true");
        using var forbidden = await reader.GetAtAsync(Accounts);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.OmniMessagingAccounts.IgnoreQueryFilters().Where(a => a.TenantId == world.Tenant).ToListAsync());
        var templates = await factory.InGlobalScopeAsync(ctx => ctx.OmniMessageTemplates.IgnoreQueryFilters().CountAsync(t => t.TenantId == world.Tenant));
        using var deleted = await owner.DeleteAtAsync($"{Accounts}/{id}");
        using var gone = await owner.GetAtAsync($"{Accounts}/{id}");

        Assert.True(created.GetProperty("has_credentials").GetBoolean());
        Assert.EndsWith("/api/v1/webhooks/omnichannel/telegram/" + id, created.GetProperty("webhook_url").GetString(), StringComparison.Ordinal);
        Assert.DoesNotContain(Token, created.GetRawText() + second.GetRawText() + await listed.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var first = stored.Single(a => a.Id == Guid.Parse(id));
        Assert.Equal("Bot Z", first.DisplayName);
        Assert.NotNull(first.ProtectedCredentials);
        Assert.DoesNotContain(Token, first.ProtectedCredentials, StringComparison.Ordinal);
        Assert.False(first.IsDefaultForChannel);
        Assert.Single(stored, a => a.IsDefaultForChannel);
        Assert.Equal(40, templates);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The connection test reaches the provider, registers the callback and reports refusals without secrets.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Connection_IsTestedAtTheProvider()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniProbe");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await owner.CreateAsync(Accounts, Telegram("Probe"))).Id();

        using var tested = await owner.PostJsonAsync($"{Accounts}/{id}/test-connection", new { register_webhook = true });
        var outcome = await tested.DataAsync();
        using var shownResponse = await owner.GetAtAsync($"{Accounts}/{id}");
        var shown = await shownResponse.DataAsync();
        factory.Provider.Refuse = true;
        using var refused = await owner.PostJsonAsync($"{Accounts}/{id}/test-connection", new { });
        factory.Provider.Refuse = false;
        using var missing = await owner.PostJsonAsync($"{Accounts}/{Guid.NewGuid()}/test-connection", new { });

        Assert.True(outcome.GetProperty("ok").GetBoolean());
        Assert.Equal("acme_bot", shown.GetProperty("telegram_bot_username").GetString());
        Assert.Contains(factory.Provider.Calls, c => c.Contains("/setWebhook", StringComparison.Ordinal) && c.Contains("secret_token", StringComparison.Ordinal));
        Assert.False((await refused.DataAsync()).GetProperty("ok").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>Invalid accounts are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Account_IsValidated()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await owner.PostJsonAsync(Accounts, new { channel_type = "fax", display_name = "x" });
        using var nameless = await owner.PostJsonAsync(Accounts, new { channel_type = "sms_twilio" });
        using var unsafeToken = await owner.PostJsonAsync(Accounts, new { channel_type = "telegram_bot", display_name = "x", credentials = new { bot_token = "../secret" } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nameless.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsafeToken.StatusCode);
    }

    /// <summary>Templates are created, filtered, previewed, sent back to draft when edited and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Template_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OmniTemplates");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var account = (await owner.CreateAsync(Accounts, Telegram("Tpl"))).Id();
        object body = new { account_id = account, template_code = "welcome", category = "utility", locale_code = "en", body_text = "Hi {{1}}", approval_status = "approved" };

        var created = await owner.CreateAsync(Templates, body);
        var id = created.Id();
        using var duplicate = await owner.PostJsonAsync(Templates, body);
        using var gaps = await owner.PostJsonAsync(Templates, new { account_id = account, template_code = "gaps", category = "utility", locale_code = "en", body_text = "{{2}}" });
        using var orphan = await owner.PostJsonAsync(Templates, new { account_id = Guid.NewGuid(), template_code = "orphan", category = "utility", locale_code = "en", body_text = "x" });
        using var listed = await reader.GetAtAsync($"{Templates}?account_id={account}&locale_code=de-CH");
        using var shown = await reader.GetAtAsync($"{Templates}/{id}");
        using var previewed = await owner.PostJsonAsync($"{Templates}/preview", new { template_id = id, variables = new Dictionary<string, string> { ["1"] = "Anna" } });
        using var updatedResponse = await owner.PutJsonAsync($"{Templates}/{id}", new { body_text = "Hello {{1}}" });
        var updated = await updatedResponse.DataAsync();
        using var refused = await reader.DeleteAtAsync($"{Templates}/{id}");
        using var deleted = await owner.DeleteAtAsync($"{Templates}/{id}");
        using var gone = await owner.GetAtAsync($"{Templates}/{id}");

        Assert.Equal("telegram_bot", created.GetProperty("channel_type").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, gaps.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, orphan.StatusCode);
        var german = await listed.DataAsync();
        Assert.Equal(4, german.GetArrayLength());
        Assert.Contains("Guten Tag", german.GetRawText(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal("Hi Anna", (await previewed.DataAsync()).GetProperty("rendered_body").GetString());
        Assert.Equal("draft", updated.GetProperty("approval_status").GetString());
        Assert.Equal("Hello {{1}}", updated.GetProperty("body_text").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static object Telegram(string name) =>
        new { channel_type = "telegram_bot", display_name = name, is_default_for_channel = true, credentials = new { bot_token = Token } };
}
