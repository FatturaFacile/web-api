// <copyright file="WithholdingRecipientsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.WithholdingRecipients;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The recipients, declarations, simulator and settlements of the withholding recipients module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class WithholdingRecipientsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/withholding-recipients";

    /// <summary>A recipient is registered, validated, changed partially, shown, listed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Recipient_IsManaged()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var lookups = await DataAsync(await client.GetAtAsync($"{Root}/lookups"));
        var id = await RegisterAsync(client, new { display_name = "Anna", regime = "author_royalty", tax_code = "RSSMRA85T10A562S" });
        using var duplicate = await client.PostJsonAsync($"{Root}/recipients", new { display_name = "B", regime = "author_royalty", tax_code = "RSSMRA85T10A562S" });
        using var invalid = await client.PostJsonAsync($"{Root}/recipients", new { regime = "other" });
        using var unknownContact = await client.PostJsonAsync($"{Root}/recipients", new { display_name = "C", regime = "author_royalty", contact_id = Guid.NewGuid() });
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/recipients/{id}", new { notes = "n" }));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/recipients"));
        using var certificate = await client.PostJsonAsync($"{Root}/recipients/{id}/certificates", Declaration());
        using var deleted = await client.DeleteAtAsync($"{Root}/recipients/{id}");
        using var gone = await client.GetAtAsync($"{Root}/recipients/{id}");

        Assert.Equal(6, lookups.GetProperty("regimes").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownContact.StatusCode);
        Assert.Equal("Anna", changed.GetProperty("display_name").GetString());
        Assert.Equal("B", shown.GetProperty("cu_causal").GetString());
        Assert.Equal(0, shown.GetProperty("certificates").GetArrayLength());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("withholding_recipients_certificate_not_applicable", await CodeAsync(certificate, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>The declaration of an agent lowers the withholding of the simulation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Declaration_ChangesTheSimulation()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientAgent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, new { display_name = "Agent", regime = "agent_25bis", enasarco_mandate = "pluri" });
        var simulation = new { recipient_profile_id = id, gross_amount = 10000, payment_date = "2026-06-15" };

        var before = await DataAsync(await client.PostJsonAsync($"{Root}/compensations/simulate", simulation));
        var certificate = await DataAsync(await client.PostJsonAsync($"{Root}/recipients/{id}/certificates", Declaration()), HttpStatusCode.Created);
        var after = await DataAsync(await client.PostJsonAsync($"{Root}/compensations/simulate", simulation));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}/certificates"));
        var certificateId = certificate.GetProperty("id").GetString();
        using var deleted = await client.DeleteAtAsync($"{Root}/certificates/{certificateId}");
        using var again = await client.DeleteAtAsync($"{Root}/certificates/{certificateId}");
        using var adHoc = await client.PostJsonAsync($"{Root}/compensations/simulate", new { gross_amount = 1, payment_date = "2026-06-15" });
        using var unknown = await client.PostJsonAsync($"{Root}/compensations/simulate", new { recipient_profile_id = Guid.NewGuid(), gross_amount = 1, payment_date = "2026-06-15" });

        Assert.Equal(1150m, before.GetProperty("irpef_withholding").GetDecimal());
        Assert.Equal(460m, after.GetProperty("irpef_withholding").GetDecimal());
        Assert.True(certificate.GetProperty("received_in_time").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, adHoc.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    /// <summary>A posted payment is numbered, listed, counted in the thresholds, locks the recipient and feeds the F24.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settlement_IsPostedAndCompiledIntoTheF24()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientSettle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, new { display_name = "Author", regime = "author_royalty", birth_date = "2000-01-01" });

        var posted = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(id, 1000)), HttpStatusCode.Created);
        var settlementId = posted.GetProperty("id").GetString();
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/settlements/{settlementId}"));
        var register = await DataAsync(await client.GetAtAsync($"{Root}/settlements?recipient_profile_id={id}&regime=author_royalty&jurisdiction=IT&tax_year=2026&accrual_month=2026-06"));
        var thresholds = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}/thresholds?year=2026"));
        using var locked = await client.PutJsonAsync($"{Root}/recipients/{id}", new { regime = "occasional_worker" });
        using var kept = await client.DeleteAtAsync($"{Root}/recipients/{id}");
        using var missing = await client.GetAtAsync($"{Root}/settlements/{Guid.NewGuid()}");
        _ = await DataAsync(await client.PutJsonAsync("/api/v1/tax-payments/profile", new { fiscal_code = "12345678901" }));
        var compiled = await DataAsync(
            await client.PostJsonAsync("/api/v1/tax-payments/f24/compile", new { year = 2026, period_type = "month", period = 6, sources = new[] { "recipients" } }),
            HttpStatusCode.Created);

        Assert.Equal("CP-2026-00001", posted.GetProperty("document_number").GetString());
        Assert.Equal(880m, shown.GetProperty("net_payable").GetDecimal());
        Assert.Equal("2026-07-16", shown.GetProperty("f24_due_date").GetString());
        Assert.Equal("1040", shown.GetProperty("f24_lines")[0].GetProperty("tax_code").GetString());
        Assert.Equal("Author", shown.GetProperty("recipient_name").GetString());
        Assert.Equal(1, register.GetArrayLength());
        Assert.Equal(0, thresholds.GetArrayLength());
        Assert.Equal("withholding_recipients_regime_locked", await CodeAsync(locked, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("withholding_recipients_recipient_has_settlements", await CodeAsync(kept, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(120m, compiled.GetProperty("f24").GetProperty("final_net_balance").GetDecimal());
    }

    /// <summary>A batch counts each payment in the next one and is rolled back as a whole.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Batch_IsAtomic()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientBatch");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, new { display_name = "Sport", regime = "amateur_sports" });
        var inactive = await RegisterAsync(client, new { display_name = "Off", regime = "amateur_sports", is_active = false });

        using var refused = await client.PostJsonAsync($"{Root}/settlements/batch", new { items = new[] { Payment(id, 4000), Payment(inactive, 100) } });
        var empty = await DataAsync(await client.GetAtAsync($"{Root}/settlements"));
        var posted = await DataAsync(
            await client.PostJsonAsync($"{Root}/settlements/batch", new { items = new[] { Payment(id, 4000), Payment(id, 5000) } }),
            HttpStatusCode.Created);
        var thresholds = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}/thresholds?year=2026"));
        using var late = await client.PostJsonAsync($"{Root}/settlements", new { recipient_profile_id = id, gross_amount = 1, payment_date = "2026-06-15", service_date = "2026-06-16" });

        Assert.Equal("withholding_recipients_recipient_inactive", await CodeAsync(refused, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(0, empty.GetArrayLength());
        Assert.Equal(2000m, posted[1].GetProperty("inps_base").GetDecimal());
        Assert.Equal("CP-2026-00002", posted[1].GetProperty("document_number").GetString());
        Assert.Equal(9000m, thresholds[1].GetProperty("current").GetDecimal());
        Assert.Equal("withholding_recipients_service_after_payment", await CodeAsync(late, HttpStatusCode.UnprocessableEntity));
    }

    /// <summary>Occasional work is paid only with an INL communication sent before the work started.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Occasional_NeedsTheInlCommunication()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientInl");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, new { display_name = "Helper", regime = "occasional_worker" });

        using var missing = await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800));
        await NotifyAsync(world.Tenant, id, new DateOnly(2026, 6, 1), new DateTime(2026, 6, 2, 0, 0, 0, DateTimeKind.Utc));
        using var expired = await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800, "2026-07-15"));
        using var late = await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800));
        await NotifyAsync(world.Tenant, id, new DateOnly(2026, 6, 10), new DateTime(2026, 6, 9, 0, 0, 0, DateTimeKind.Utc));
        var posted = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800)), HttpStatusCode.Created);
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}"));

        Assert.Equal("withholding_recipients_inl_notification_missing", await CodeAsync(missing, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("withholding_recipients_inl_notification_expired", await CodeAsync(expired, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("withholding_recipients_inl_notification_late", await CodeAsync(late, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(638m, posted.GetProperty("net_payable").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, posted.GetProperty("inl_notification_id").ValueKind);
        Assert.Equal(2, shown.GetProperty("inl_notifications").GetArrayLength());
    }

    /// <summary>A read-only accountant can read and simulate but not write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadOnlyMember_CannotWrite()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await client.GetAtAsync($"{Root}/recipients");
        using var simulate = await client.PostJsonAsync($"{Root}/compensations/simulate", new { regime = "author_royalty", gross_amount = 100, payment_date = "2026-06-15" });
        using var write = await client.PostJsonAsync($"{Root}/recipients", new { display_name = "A", regime = "author_royalty" });

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, simulate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static object Declaration() => new { fiscal_year = 2026, received_on = "2025-12-20", valid_from = "2026-01-01", valid_to = "2026-12-31" };

    private static object Payment(string? recipientId, decimal gross, string date = "2026-06-15") =>
        new { recipient_profile_id = recipientId, gross_amount = gross, payment_date = date };

    private static async Task<string?> RegisterAsync(HttpClient client, object body)
    {
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/recipients", body), HttpStatusCode.Created);
        return created.GetProperty("id").GetString();
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private Task<int> NotifyAsync(Guid tenant, string? recipientId, DateOnly start, DateTime sentAt) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var entry = context.Add(new OccasionalInlNotification
            {
                RecipientProfileId = Guid.Parse(recipientId!),
                Status = InlNotificationStatuses.Sent,
                WorkStartDate = start,
                WorkEndDate = start.AddDays(20),
                ActivityDescription = "Help",
                SentAt = sentAt,
            });
            entry.Property(n => n.TenantId).CurrentValue = tenant;
            return await context.SaveChangesAsync();
        });
}
