// <copyright file="CommunicationCampaignListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Communication;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Mail merge: campaigns with their own recipient list.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CommunicationCampaignListTests(CommunicationFactory factory) : IClassFixture<CommunicationFactory>
{
    private const string Campaigns = "/api/v1/communication/campaigns";

    private const string Text = "Name;Email;Amount\nAnna;anna@example.ch;1.234,50\nBruno;bruno@example.ch;\nBad;nope;1";

    /// <summary>A list is read, stored, previewed, tested with the signed-in user only and sent once on request.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ServiceNotice_IsPreviewedTestedAndSent()
    {
        var world = await factory.SeedCatalogWorldAsync("MailMerge");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var parsed = await owner.PostJsonAsync($"{Campaigns}/list/parse", new { text = Text });
        var created = await owner.CreateAsync(Campaigns, new { name = "Notice", channel = "email", purpose = "service", subject = "For {{name}}", body = "You owe {{amount}}" });
        var id = created.Id();
        using var withoutList = await owner.PostJsonAsync($"{Campaigns}/{id}/send", new { });
        using var saved = await owner.PutJsonAsync($"{Campaigns}/{id}/list", new { text = Text });
        using var shown = await owner.GetAtAsync($"{Campaigns}/{id}/list");
        using var message = await owner.GetAtAsync($"{Campaigns}/{id}/message?position=1");
        using var beyond = await owner.GetAtAsync($"{Campaigns}/{id}/message?position=2");
        using var tested = await owner.PostJsonAsync($"{Campaigns}/{id}/test", new { position = 0 });
        var beforeSend = await LogsAsync(world.Tenant);
        using var segmented = await owner.PutJsonAsync($"{Campaigns}/{id}", new { segment_id = Guid.NewGuid() });
        using var otherChannel = await owner.PutJsonAsync($"{Campaigns}/{id}", new { channel = "sms" });
        using var sent = await owner.PostJsonAsync($"{Campaigns}/{id}/send", new { });
        var afterSend = await LogsAsync(world.Tenant);

        Assert.Equal(2, (await parsed.DataAsync()).GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutList.StatusCode);
        Assert.Equal(1, (await saved.DataAsync()).GetProperty("invalid_count").GetInt32());
        Assert.Equal("email", (await shown.DataAsync()).GetProperty("email_column").GetString());
        var second = await message.DataAsync();
        Assert.Equal("For Bruno", second.GetProperty("subject").GetString());
        Assert.Equal("amount", second.GetProperty("empty_fields")[0].GetString());
        Assert.Equal(HttpStatusCode.NotFound, beyond.StatusCode);
        Assert.Equal(HttpStatusCode.OK, tested.StatusCode);
        Assert.Equal(world.OwnerEmail, Assert.Single(beforeSend).Recipient);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, segmented.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otherChannel.StatusCode);
        Assert.Equal(2, (await sent.DataAsync()).GetProperty("sent_count").GetInt32());
        Assert.Equal(3, afterSend.Count);
        Assert.Contains(afterSend, l => string.Equals(l.Recipient, "anna@example.ch", StringComparison.Ordinal) && string.Equals(l.Subject, "For Anna", StringComparison.Ordinal));
    }

    /// <summary>A list does not bypass consent; it can be removed, and only writers may change it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MarketingList_NeedsConsentAndCanBeRemoved()
    {
        var world = await factory.SeedCatalogWorldAsync("MailMergeConsent");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var id = (await owner.CreateAsync(Campaigns, new { name = "Offer", channel = "email", purpose = "marketing", body = "Hi" })).Id();
        using var forbidden = await reader.PutJsonAsync($"{Campaigns}/{id}/list", new { text = Text });
        using var unknownField = await owner.PostJsonAsync($"{Campaigns}/list/parse", new { text = "email", email_column = "nope" });
        using var saved = await owner.PutJsonAsync($"{Campaigns}/{id}/list", new { text = Text });
        using var preview = await owner.GetAtAsync($"{Campaigns}/{id}/preview");
        using var scheduled = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(1) });
        using var removed = await owner.DeleteAtAsync($"{Campaigns}/{id}/list");
        using var gone = await owner.GetAtAsync($"{Campaigns}/{id}/list");
        using var savedAgain = await owner.PutJsonAsync($"{Campaigns}/{id}/list", new { text = Text });
        using var deleted = await owner.DeleteAtAsync($"{Campaigns}/{id}");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CampaignRecipientLists.IgnoreQueryFilters().SingleAsync(l => l.TenantId == world.Tenant));

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownField.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var audience = await preview.DataAsync();
        Assert.Equal(0, audience.GetProperty("deliverable").GetInt32());
        Assert.Equal(2, audience.GetProperty("suppressed").GetProperty("no_consent").GetInt32());
        Assert.Equal("scheduled", (await scheduled.DataAsync()).GetProperty("status").GetString());
        Assert.Equal("draft", (await removed.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, gone.StatusCode);
        Assert.Equal(HttpStatusCode.OK, savedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(("[]", 0), (stored.Entries, stored.EntryCount));
    }

    private Task<List<DeliveryLog>> LogsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.DeliveryLogs.IgnoreQueryFilters().Where(l => l.TenantId == tenant).ToListAsync());
}
