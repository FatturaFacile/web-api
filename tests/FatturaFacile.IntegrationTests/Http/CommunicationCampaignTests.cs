// <copyright file="CommunicationCampaignTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Api.Communication;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The document, preference and campaign routes of communication.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CommunicationCampaignTests(CommunicationFactory factory) : IClassFixture<CommunicationFactory>
{
    private const string Root = "/api/v1/communication";

    private const string Campaigns = Root + "/campaigns";

    /// <summary>A campaign writes only to consenting contacts that did not opt out, and every outcome is stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Campaign_SendsToConsentingContactsOnly()
    {
        var world = await factory.SeedCatalogWorldAsync("CommCampaign");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (segment, consenting, optedOut) = await SeedAudienceAsync(world.Tenant);

        using var preferences = await owner.PutJsonAsync($"{Root}/contacts/{optedOut}/preferences", new { channel = "sms", is_opted_out = true, reason = "asked" });
        var created = await owner.CreateAsync(Campaigns, new { name = "Spring", channel = "sms", segment_id = segment, body = "Hi {{ first_name }}" });
        var id = created.Id();
        using var preview = await owner.GetAtAsync($"{Campaigns}/{id}/preview");
        using var sent = await owner.PostJsonAsync($"{Campaigns}/{id}/send", new { });
        using var again = await owner.PostJsonAsync($"{Campaigns}/{id}/send", new { });
        using var locked = await owner.PutJsonAsync($"{Campaigns}/{id}", new { name = "Late" });
        using var notCancellable = await owner.PostJsonAsync($"{Campaigns}/{id}/cancel", new { });
        using var notDeletable = await owner.DeleteAtAsync($"{Campaigns}/{id}");
        using var recipients = await owner.GetAtAsync($"{Campaigns}/{id}/recipients?status=suppressed");
        using var listed = await owner.GetAtAsync($"{Campaigns}?status=completed&channel=sms");
        using var badFilter = await owner.GetAtAsync($"{Campaigns}?status=nope");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CampaignRecipients.IgnoreQueryFilters().Where(r => r.TenantId == world.Tenant).ToListAsync());
        var logs = await factory.InGlobalScopeAsync(ctx => ctx.DeliveryLogs.IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ToListAsync());

        var counts = await sent.DataAsync();
        var reasons = (await preview.DataAsync()).GetProperty("suppressed");
        Assert.Equal(HttpStatusCode.OK, preferences.StatusCode);
        Assert.Equal(1, reasons.GetProperty("opted_out").GetInt32());
        Assert.Equal(1, reasons.GetProperty("no_consent").GetInt32());
        Assert.Equal(1, reasons.GetProperty("no_address").GetInt32());
        Assert.Equal("completed", counts.GetProperty("status").GetString());
        Assert.Equal(4, counts.GetProperty("recipients_count").GetInt32());
        Assert.Equal(1, counts.GetProperty("sent_count").GetInt32());
        Assert.Equal(3, counts.GetProperty("suppressed_count").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, locked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notCancellable.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notDeletable.StatusCode);
        Assert.Equal(3, (await recipients.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await listed.DataAsync()).GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        Assert.Equal(consenting, stored.Single(r => string.Equals(r.Status, CampaignRecipientStatuses.Sent, StringComparison.Ordinal)).ContactId);
        Assert.Equal(DeliveryMessageTypes.Campaign, Assert.Single(logs).MessageType);
    }

    /// <summary>A campaign is changed partially, scheduled, cancelled and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Campaign_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("CommLifecycle");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (segment, _, _) = await SeedAudienceAsync(world.Tenant);
        object body = new { name = "News", channel = "email", purpose = "newsletter", subject = "S", body = "B" };

        var created = await owner.CreateAsync(Campaigns, body);
        var id = created.Id();
        using var forbidden = await reader.PostJsonAsync(Campaigns, body);
        using var invalid = await owner.PostJsonAsync(Campaigns, new { name = string.Empty, channel = "fax" });
        using var unknownSegment = await owner.PostJsonAsync(Campaigns, new { name = "x", channel = "email", body = "b", segment_id = Guid.NewGuid() });
        using var noSegment = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(1) });
        using var noAudience = await owner.GetAtAsync($"{Campaigns}/{id}/preview");
        using var updated = await owner.PutJsonAsync($"{Campaigns}/{id}", new { segment_id = segment, subject = (string?)null });
        using var past = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(-1) });
        using var scheduled = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(1) });
        using var cancelled = await reader.GetAtAsync($"{Campaigns}/{id}");
        using var cancel = await owner.PostJsonAsync($"{Campaigns}/{id}/cancel", new { });
        using var deleted = await owner.DeleteAtAsync($"{Campaigns}/{id}");
        using var gone = await owner.GetAtAsync($"{Campaigns}/{id}");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.TenantId == world.Tenant));

        var changed = await updated.DataAsync();
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSegment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noSegment.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAudience.StatusCode);
        Assert.Equal("News", changed.GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        Assert.Equal("scheduled", (await scheduled.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Null(stored.Subject);
        Assert.Equal(CampaignStatuses.Cancelled, stored.Status);
        Assert.NotNull(stored.DeletedAt);
    }

    /// <summary>A scheduled campaign whose time has come is sent by the runner, inside its company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DueCampaign_IsSentByTheRunner()
    {
        var world = await factory.SeedCatalogWorldAsync("CommDue");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (segment, _, _) = await SeedAudienceAsync(world.Tenant);
        var id = Guid.Parse((await owner.CreateAsync(Campaigns, new { name = "Due", channel = "sms", segment_id = segment, body = "B" })).Id());
        using var scheduled = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(1) });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.Id == id);
            row.ScheduledAt = DateTime.UtcNow.AddMinutes(-1);
            return await ctx.SaveChangesAsync();
        });

        _ = await factory.Services.GetRequiredService<CampaignScheduleRunner>().RunAsync(CancellationToken.None);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.Id == id));

        Assert.Equal(HttpStatusCode.OK, scheduled.StatusCode);
        Assert.Equal(CampaignStatuses.Completed, stored.Status);
        Assert.Equal(4, stored.RecipientsCount);
        Assert.Equal(2, stored.SentCount);
    }

    /// <summary>Preferences list every channel; unknown contacts and bad requests are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Preferences_AreShownAndChanged()
    {
        var world = await factory.SeedCatalogWorldAsync("CommPreferences");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, consenting, _) = await SeedAudienceAsync(world.Tenant);
        var route = $"{Root}/contacts/{consenting}/preferences";

        using var before = await owner.GetAtAsync(route);
        using var opted = await owner.PutJsonAsync(route, new { channel = "sms", is_opted_out = true, reason = "no" });
        using var back = await owner.PutJsonAsync(route, new { channel = "sms", is_opted_out = false, reason = "ignored" });
        using var invalid = await owner.PutJsonAsync(route, new { channel = "fax" });
        using var absent = await owner.GetAtAsync($"{Root}/contacts/{Guid.NewGuid()}/preferences");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ContactChannelPreferences.IgnoreQueryFilters().SingleAsync(p => p.TenantId == world.Tenant));

        var rows = await before.DataAsync();
        Assert.Equal(4, rows.GetArrayLength());
        Assert.Contains(rows.EnumerateArray(), r => IsSms(r) && r.GetProperty("can_receive_marketing").GetBoolean());
        Assert.Contains((await opted.DataAsync()).EnumerateArray(), r => IsSms(r) && r.GetProperty("is_opted_out").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, back.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.False(stored.IsOptedOut);
        Assert.Null(stored.Reason);
    }

    /// <summary>Invoices and quotes are sent to the contact and logged as documents.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Documents_AreSentAndLogged()
    {
        var world = await factory.SeedCatalogWorldAsync("CommDocuments");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, consenting, _) = await SeedAudienceAsync(world.Tenant);
        var (invoice, quote) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var draft = new Invoice(consenting, "DOC-I1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            draft.AssignTenant(world.Tenant);
            var offer = new Quote(consenting, "DOC-Q1", new DateOnly(2026, 3, 1), "CHF");
            offer.AssignTenant(world.Tenant);
            ctx.AddRange(draft, offer);
            _ = await ctx.SaveChangesAsync();
            return (draft.Id, offer.Id);
        });
        var route = $"{Root}/documents/send";

        var email = await owner.CreateAsync(route, new { document_type = "invoice", document_id = invoice, channel = "email" });
        var sms = await owner.CreateAsync(route, new { document_type = "quote", document_id = quote, channel = "sms", message = "Please check" });
        using var noRecipient = await owner.PostJsonAsync(route, new { document_type = "quote", document_id = quote, channel = "telegram" });
        using var badRecipient = await owner.PostJsonAsync(route, new { document_type = "quote", document_id = quote, channel = "email", recipient = "nobody" });
        using var absent = await owner.PostJsonAsync(route, new { document_type = "invoice", document_id = Guid.NewGuid(), channel = "email" });
        using var invalid = await owner.PostJsonAsync(route, new { document_type = "order" });
        var logs = await factory.InGlobalScopeAsync(ctx => ctx.DeliveryLogs.IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ToListAsync());

        Assert.Equal("simulated", email.GetProperty("status").GetString());
        Assert.Equal("Document DOC-I1", email.GetProperty("subject").GetString());
        Assert.Equal("+41791112233", sms.GetProperty("recipient").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRecipient.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRecipient.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(2, logs.Count);
        Assert.All(logs, l => Assert.Equal(DeliveryMessageTypes.Document, l.MessageType));
    }

    /// <summary>The document routes send the PDF by e-mail and list what was sent for that document only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DocumentEmails_AreSentAndListedPerDocument()
    {
        var world = await factory.SeedCatalogWorldAsync("CommDocumentEmails");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var (_, consenting, _) = await SeedAudienceAsync(world.Tenant);
        var (invoice, note) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var draft = new Invoice(consenting, "MAIL-I1", InvoiceTypes.Standard, new DateOnly(2026, 3, 1), "CHF");
            draft.AssignTenant(world.Tenant);
            var shipment = new DeliveryNote(consenting, "MAIL-D1", new DateOnly(2026, 3, 1));
            shipment.AssignTenant(world.Tenant);
            ctx.AddRange(draft, shipment);
            _ = await ctx.SaveChangesAsync();
            return (draft.Id, shipment.Id);
        });

        var toContact = await owner.CreateAsync($"/api/v1/documents/invoice/{invoice}/email", new { });
        var toOther = await owner.CreateAsync($"/api/v1/documents/delivery_note/{note}/email", new { to = "depot@example.test", message = "Ramp 3" });
        using var badRecipient = await owner.PostJsonAsync($"/api/v1/documents/invoice/{invoice}/email", new { to = "nobody" });
        using var absent = await owner.PostJsonAsync($"/api/v1/documents/delivery_note/{Guid.NewGuid()}/email", new { });
        using var unknownType = await owner.PostJsonAsync($"/api/v1/documents/order/{invoice}/email", new { });
        using var refused = await denied.PostJsonAsync($"/api/v1/documents/invoice/{invoice}/email", new { });
        using var refusedList = await denied.GetAtAsync($"/api/v1/documents/invoice/{invoice}/emails");
        using var listed = await owner.GetAtAsync($"/api/v1/documents/delivery_note/{note}/emails");

        Assert.Equal("simulated", toContact.GetProperty("status").GetString());
        Assert.Equal("Document MAIL-D1", toOther.GetProperty("subject").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRecipient.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, refusedList.StatusCode);
        Assert.Equal("depot@example.test", Assert.Single((await listed.DataAsync()).EnumerateArray()).GetProperty("recipient").GetString());
    }

    /// <summary>A due campaign whose segment was removed is marked failed and is not tried again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DueCampaign_WithoutSegment_FailsOnce()
    {
        var world = await factory.SeedCatalogWorldAsync("CommDueBroken");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (segment, _, _) = await SeedAudienceAsync(world.Tenant);
        var id = Guid.Parse((await owner.CreateAsync(Campaigns, new { name = "Gone", channel = "sms", segment_id = segment, body = "B" })).Id());
        using var scheduled = await owner.PostJsonAsync($"{Campaigns}/{id}/schedule", new { scheduled_at = DateTimeOffset.UtcNow.AddDays(1) });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.Id == id);
            row.ScheduledAt = DateTime.UtcNow.AddMinutes(-1);
            row.SegmentId = Guid.NewGuid();
            return await ctx.SaveChangesAsync();
        });
        var runner = factory.Services.GetRequiredService<CampaignScheduleRunner>();

        _ = await runner.RunAsync(CancellationToken.None);
        var first = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.Id == id));
        _ = await runner.RunAsync(CancellationToken.None);
        var second = await factory.InGlobalScopeAsync(ctx => ctx.CommunicationCampaigns.IgnoreQueryFilters().SingleAsync(c => c.Id == id));
        using var deleted = await owner.DeleteAtAsync($"{Campaigns}/{id}");

        Assert.Equal(HttpStatusCode.OK, scheduled.StatusCode);
        Assert.Equal(CampaignStatuses.Failed, first.Status);
        Assert.Equal(first.LockVersion, second.LockVersion);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    private static bool IsSms(JsonElement row) => string.Equals(row.GetProperty("channel").GetString(), "sms", StringComparison.Ordinal);

    private static Contact NewContact(Guid tenant, string firstName, string? phone)
    {
        var contact = new Contact(ContactTypes.Customer, "CH");
        contact.SetLegalProfile(null, null, firstName, "Segment");
        contact.SetChannels(firstName.ToLowerInvariant() + "@example.com", phone);
        contact.AssignTenant(tenant);
        return contact;
    }

    private static ConsentLedgerEntry Grant(Guid tenant, int sequence, Guid contact, string purpose)
    {
        var entry = new ConsentLedgerEntry(
            sequence,
            DsarSubjectTypes.CustomerContact,
            contact.ToString(),
            "hash",
            purpose,
            true,
            "1",
            DateTime.UtcNow,
            null,
            null,
            ConsentProofChannels.WebForm,
            ConsentLedgerEntry.GenesisHash);
        entry.AssignTenant(tenant);
        return entry;
    }

    /// <summary>Seeds four members: one reachable, one that opts out, one without consent and one without a phone number.</summary>
    /// <param name="tenant">The company.</param>
    /// <returns>The segment, the reachable contact and the one that opts out.</returns>
    private Task<(Guid Segment, Guid Consenting, Guid OptedOut)> SeedAudienceAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var consenting = NewContact(tenant, "Anna", "+41791112233");
            var optedOut = NewContact(tenant, "Bruno", "+41791112244");
            var silent = NewContact(tenant, "Carla", "+41791112255");
            var unreachable = NewContact(tenant, "Dario", null);
            var segment = new CrmSegment { Name = "Segment", Filters = /*lang=json,strict*/ "[{\"field\":\"last_name\",\"operator\":\"eq\",\"value\":\"Segment\"}]" };
            segment.AssignTenant(tenant);
            ctx.AddRange(consenting, optedOut, silent, unreachable, segment);
            ctx.AddRange(
                Grant(tenant, 1, consenting.Id, "MARKETING_SMS"),
                Grant(tenant, 2, optedOut.Id, "MARKETING_SMS"),
                Grant(tenant, 3, unreachable.Id, "MARKETING_SMS"));
            _ = await ctx.SaveChangesAsync();
            return (segment.Id, consenting.Id, optedOut.Id);
        });
}
