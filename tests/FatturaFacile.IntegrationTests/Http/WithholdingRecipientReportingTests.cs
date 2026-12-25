// <copyright file="WithholdingRecipientReportingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The INL communications, dashboard, annual records and payment flows of the withholding recipients module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class WithholdingRecipientReportingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/withholding-recipients";

    /// <summary>A communication is prepared, downloaded, sent, used to pay the worker and cancelled.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task InlCommunication_GatesThePaymentOfOccasionalWork()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientInlApi");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await RegisterAsync(client, new { display_name = "Helper <&>", regime = "occasional_worker" });
        var other = await RegisterAsync(client, new { display_name = "Author", regime = "author_royalty" });

        using var invalid = await client.PostJsonAsync($"{Root}/recipients/{id}/inl-notifications", new { work_start_date = "2026-06-10", work_end_date = "2026-06-01" });
        using var refused = await client.PostJsonAsync($"{Root}/recipients/{other}/inl-notifications", Work());
        using var unknown = await client.GetAtAsync($"{Root}/recipients/{Guid.NewGuid()}/inl-notifications");
        var draft = await DataAsync(await client.PostJsonAsync($"{Root}/recipients/{id}/inl-notifications", Work()), HttpStatusCode.Created);
        var notification = draft.GetProperty("id").GetString();
        var download = $"{Root}/inl-notifications/{notification}/download";
        using var pdf = await client.GetAtAsync(download);
        using var xml = await client.GetAtAsync($"{download}?format=xml");
        using var json = await client.GetAtAsync($"{download}?format=json");
        using var badFormat = await client.GetAtAsync($"{download}?format=doc");
        using var unpaid = await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800));
        var sent = await DataAsync(await client.PostJsonAsync($"{Root}/inl-notifications/{notification}/mark-sent", new { protocol_reference = "P-1", sent_at = "2026-06-09T10:00:00Z" }));
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(id, 800)), HttpStatusCode.Created);
        var cancelled = await DataAsync(await client.PostJsonAsync($"{Root}/inl-notifications/{notification}/cancel", new { }));
        using var resent = await client.PostJsonAsync($"{Root}/inl-notifications/{notification}/mark-sent", new { });
        using var missing = await client.PostJsonAsync($"{Root}/inl-notifications/{Guid.NewGuid()}/cancel", new { });
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/recipients/{id}/inl-notifications"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("withholding_recipients_inl_not_applicable", await CodeAsync(refused, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("draft", draft.GetProperty("status").GetString());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.Contains("<Nominativo>Helper &lt;&amp;&gt;</Nominativo>", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Contains("\"destinatario\"", await json.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
        Assert.Equal("withholding_recipients_inl_notification_missing", await CodeAsync(unpaid, HttpStatusCode.UnprocessableEntity));
        Assert.True(sent.GetProperty("sent_before_start").GetBoolean());
        Assert.Equal("cancelled", cancelled.GetProperty("status").GetString());
        Assert.Equal("withholding_recipients_inl_cancelled", await CodeAsync(resent, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, listed.GetArrayLength());
    }

    /// <summary>The dashboard reports the earnings of the year and the alerts, and filters them.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Dashboard_ReportsEarningsAndAlerts()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientDashboard");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var author = await RegisterAsync(client, new { display_name = "Author", regime = "author_royalty", birth_date = "2000-01-01" });
        _ = await RegisterAsync(client, new { display_name = "Agent", regime = "agent_25bis" });
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(author, 1000)), HttpStatusCode.Created);

        using var all = await client.GetAtAsync($"{Root}/dashboard?year=2026");
        var body = await all.ReadJsonAsync();
        var alerted = await DataAsync(await client.GetAtAsync($"{Root}/dashboard?year=2026&only_alerts=1"));
        var searched = await DataAsync(await client.GetAtAsync($"{Root}/dashboard?year=2026&search=auth&regime=author_royalty&jurisdiction=IT&cu_causal=B"));
        using var invalid = await client.GetAtAsync($"{Root}/dashboard?regime=other&only_alerts=yes");

        var meta = body.GetProperty("meta");
        Assert.Equal(2, body.GetProperty("data").GetArrayLength());
        Assert.Equal(2, meta.GetProperty("recipients").GetInt32());
        Assert.Equal(1, meta.GetProperty("with_alerts").GetInt32());
        Assert.Equal(1000m, meta.GetProperty("ytd_gross_eur").GetDecimal());
        Assert.Equal("agent_certificate_missing", alerted[0].GetProperty("alerts")[0].GetString());
        Assert.Equal(1, searched.GetArrayLength());
        Assert.Equal(120m, searched[0].GetProperty("ytd_withheld").GetDecimal());
        Assert.Equal(1, searched[0].GetProperty("payments").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    /// <summary>The annual records and the monthly flows total the posted compensations.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AnnualRecordsAndFlows_TotalThePostedCompensations()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientFlows");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var author = await RegisterAsync(client, new { display_name = "=Author", regime = "author_royalty", birth_date = "2000-01-01" });
        var sport = await RegisterAsync(client, new { display_name = "Sport", regime = "amateur_sports" });
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(author, 1000)), HttpStatusCode.Created);
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/settlements", Payment(sport, 9000)), HttpStatusCode.Created);

        var preview = await DataAsync(await client.GetAtAsync($"{Root}/flows/f24?accrual_month=2026-06"));
        using var csv = await client.GetAtAsync($"{Root}/flows/f24/export?accrual_month=2026-06");
        using var uniEmens = await client.GetAtAsync($"{Root}/flows/uniemens?accrual_month=2026-06");
        using var badMonth = await client.GetAtAsync($"{Root}/flows/f24?accrual_month=2026-13");
        using var noMonth = await client.GetAtAsync($"{Root}/flows/uniemens");
        var generated = await DataAsync(await client.PostJsonAsync($"{Root}/annual-returns/generate", new { tax_year = 2026 }), HttpStatusCode.Created);
        var again = await DataAsync(await client.PostJsonAsync($"{Root}/annual-returns/generate", new { tax_year = 2026, recipient_profile_id = author }), HttpStatusCode.Created);
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/annual-returns?tax_year=2026"));
        using var export = await client.GetAtAsync($"{Root}/annual-returns/export?tax_year=2026");
        using var noYear = await client.GetAtAsync($"{Root}/annual-returns/export");
        using var unknown = await client.PostJsonAsync($"{Root}/annual-returns/generate", new { tax_year = 2026, recipient_profile_id = Guid.NewGuid() });

        Assert.Equal("2026-07-16", preview.GetProperty("due_date").GetString());
        Assert.NotEqual(0, preview.GetProperty("lines").GetArrayLength());
        Assert.Contains("section;tax_code;reference_month", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var xml = await uniEmens.Content.ReadAsStringAsync();
        Assert.Contains("<TipoRapporto>SportDilettantistico</TipoRapporto>", xml, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noMonth.StatusCode);
        Assert.Equal(2, generated.GetArrayLength());
        Assert.Equal(1, again.GetArrayLength());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Contains(1000.ToString(CultureInfo.InvariantCulture) + ".00", await export.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }

    /// <summary>A read-only member reads the dashboard and records but cannot file or export.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadOnlyMember_CannotExport()
    {
        var world = await factory.SeedInvoicingWorldAsync("RecipientReportReader");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var dashboard = await client.GetAtAsync($"{Root}/dashboard");
        using var records = await client.GetAtAsync($"{Root}/annual-returns");
        using var flow = await client.GetAtAsync($"{Root}/flows/f24?accrual_month=2026-06");
        using var generate = await client.PostJsonAsync($"{Root}/annual-returns/generate", new { tax_year = 2026 });

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
        Assert.Equal(HttpStatusCode.OK, records.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, flow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, generate.StatusCode);
    }

    private static object Work() => new { work_start_date = "2026-06-10", work_end_date = "2026-06-20", activity_description = "Help", estimated_compensation = 800 };

    private static object Payment(string? recipientId, decimal gross) =>
        new { recipient_profile_id = recipientId, gross_amount = gross, payment_date = "2026-06-15" };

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
}
