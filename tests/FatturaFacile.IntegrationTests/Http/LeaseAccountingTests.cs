// <copyright file="LeaseAccountingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The lease contracts, their measurement, the postings and the maturity analysis.</summary>
/// <param name="factory">The API host.</param>
public sealed class LeaseAccountingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/leases";
    private const string Contracts = Root + "/contracts";

    [Fact]
    public async Task Drafts_AreCreatedListedChangedAndDeleted()
    {
        await using var scene = await Scene.OpenAsync(factory, "LeaseDrafts");

        var first = await scene.Client.CreateAsync(Contracts, Terms("Office Milano"));
        var second = await scene.Client.CreateAsync(Contracts, Terms("Van"));
        using var invalid = await scene.Client.PostAsJsonAsync(Contracts, new { });
        using var references = await scene.Client.PostAsJsonAsync(Contracts, new { title = "x", lessor_name = "y", asset_class = "other", currency = "EUR", commencement_date = "2026-01-01", term_months = 12, payment_amount = 1, incremental_borrowing_rate_percent = 1, lessor_contact_id = Guid.NewGuid(), fixed_asset_id = Guid.NewGuid(), rou_asset_account_id = Guid.NewGuid() });
        using var forbidden = await scene.Reader.PostAsJsonAsync(Contracts, Terms("Nope"));
        using var listed = await scene.Reader.GetAtAsync(Contracts + "?search=milano&status=draft&asset_class=real_estate&currency=EUR&exemption=none");
        using var updated = await scene.Client.PutAsJsonAsync($"{Contracts}/{first.Id()}", new { title = "Office Roma" });
        using var shown = await scene.Client.GetAtAsync($"{Contracts}/{first.Id()}");
        using var cancelled = await scene.Client.PostAsJsonAsync($"{Contracts}/{first.Id()}/cancel", new { reason = "Not signed" });
        using var frozen = await scene.Client.PutAsJsonAsync($"{Contracts}/{first.Id()}", new { title = "Again" });
        using var kept = await scene.Client.DeleteAtAsync($"{Contracts}/{first.Id()}");
        using var deleted = await scene.Client.DeleteAtAsync($"{Contracts}/{second.Id()}");
        using var gone = await scene.Client.GetAtAsync($"{Contracts}/{second.Id()}");

        Assert.StartsWith("LS-", first.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("title", "lessor_name", "asset_class", "currency", "commencement_date", "term_months", "payment_amount", "incremental_borrowing_rate_percent");
        (await references.ReadJsonAsync()).AssertErrors("lessor_contact_id", "fixed_asset_id", "rou_asset_account_id");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("Office Roma", Text((await updated.ReadJsonAsync()).GetProperty("data"), "title"));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kept.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Lifecycle_ActivatesPostsRemeasuresAndReports()
    {
        await using var scene = await Scene.OpenAsync(factory, "LeaseLifecycle");
        var id = (await scene.Client.CreateAsync(Contracts, Terms("Plant"))).Id();
        var lease = $"{Contracts}/{id}";

        using var preview = await scene.Reader.GetAtAsync(lease + "/preview");
        using var early = await scene.Client.PostAsJsonAsync(lease + "/post-periods", new { through_date = "2026-03-31" });
        using var readerActivates = await scene.Reader.PostAsJsonAsync(lease + "/activate", new { });
        using var activated = await scene.Client.PostAsJsonAsync(lease + "/activate", new { });
        using var twice = await scene.Client.PostAsJsonAsync(lease + "/activate", new { });
        using var future = await scene.Client.PostAsJsonAsync(lease + "/post-periods", new { through_date = "2999-01-01" });
        using var posted = await scene.Client.PostAsJsonAsync(lease + "/post-periods", new { through_date = "2026-03-31" });
        using var repeated = await scene.Client.PostAsJsonAsync(lease + "/post-periods", new { through_date = "2026-03-31" });
        using var alreadyPosted = await scene.Client.PostAsJsonAsync(lease + "/remeasure", new { effective_date = "2026-03-01", reason = "modification", new_discount_rate_percent = 5 });
        using var notStart = await scene.Client.PostAsJsonAsync(lease + "/remeasure", new { effective_date = "2026-04-02", reason = "modification", new_discount_rate_percent = 5 });
        using var indexRate = await scene.Client.PostAsJsonAsync(lease + "/remeasure", new { effective_date = "2026-04-01", reason = "index_change", new_payment_amount = 1100, new_discount_rate_percent = 5 });
        using var indexed = await scene.Client.PostAsJsonAsync(lease + "/remeasure", new { effective_date = "2026-04-01", reason = "index_change", new_payment_amount = 1100 });
        using var shortened = await scene.Client.PostAsJsonAsync(lease + "/remeasure", new { effective_date = "2026-05-01", reason = "reassessment", new_discount_rate_percent = 5, remaining_term_months = 2 });
        using var schedule = await scene.Client.GetAtAsync(lease + "/schedule");
        using var firstRows = await scene.Client.GetAtAsync(lease + "/schedule?version_number=1");
        using var noVersion = await scene.Client.GetAtAsync(lease + "/schedule?version_number=9");
        using var versions = await scene.Client.GetAtAsync(lease + "/versions");
        using var maturity = await scene.Client.GetAtAsync(Root + "/reports/maturity?as_of=2026-04-30&currency=EUR");
        using var badReport = await scene.Client.GetAtAsync(Root + "/reports/maturity?as_of=tomorrow&currency=USD");
        using var run = await scene.Client.PostAsJsonAsync(Root + "/postings/run", new { through_date = "2026-06-30" });
        using var expired = await scene.Client.GetAtAsync(lease);

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(12, (await preview.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerActivates.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal("active", Text((await activated.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);
        Assert.Equal(3, (await posted.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await repeated.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, alreadyPosted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notStart.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, indexRate.StatusCode);
        Assert.Equal(HttpStatusCode.Created, indexed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, shortened.StatusCode);
        Assert.Equal(6, (await schedule.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(12, (await firstRows.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, noVersion.StatusCode);
        Assert.Equal(3, (await versions.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, maturity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReport.StatusCode);
        Assert.Equal(HttpStatusCode.OK, run.StatusCode);
        Assert.Equal("expired", Text((await expired.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    [Fact]
    public async Task ExemptLease_HasNoSchedule_AndIsReportedAsCommitment()
    {
        await using var scene = await Scene.OpenAsync(factory, "LeaseExempt");
        var id = (await scene.Client.CreateAsync(Contracts, new { title = "Printer", lessor_name = "L", asset_class = "it_equipment", currency = "EUR", commencement_date = "2026-01-01", term_months = 12, payment_amount = 50, incremental_borrowing_rate_percent = 3, exemption = "short_term" })).Id();

        using var preview = await scene.Client.GetAtAsync($"{Contracts}/{id}/preview");
        using var activated = await scene.Client.PostAsJsonAsync($"{Contracts}/{id}/activate", new { post_recognition = false });
        using var remeasure = await scene.Client.PostAsJsonAsync($"{Contracts}/{id}/remeasure", new { effective_date = "2026-02-01", reason = "modification", new_discount_rate_percent = 1 });
        using var post = await scene.Client.PostAsJsonAsync($"{Contracts}/{id}/post-periods", new { through_date = "2026-03-31" });
        using var maturity = await scene.Client.GetAtAsync(Root + "/reports/maturity?as_of=2026-01-01");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, preview.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, remeasure.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, post.StatusCode);
        var section = (await maturity.ReadJsonAsync()).GetProperty("data").GetProperty("currencies")[0];
        Assert.Equal("600.00", Text(section.GetProperty("exempt_commitments"), "within_one_year"));
    }

    private static object Terms(string title) => new
    {
        title,
        lessor_name = "Immobiliare SA",
        asset_class = "real_estate",
        currency = "EUR",
        commencement_date = "2026-01-01",
        term_months = 12,
        payment_amount = 1000,
        incremental_borrowing_rate_percent = 6,
    };

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private sealed class Scene : IAsyncDisposable
    {
        private Scene(HttpClient client, HttpClient reader)
        {
            Client = client;
            Reader = reader;
        }

        public HttpClient Client { get; }

        public HttpClient Reader { get; }

        public static async Task<Scene> OpenAsync(ApiFactory factory, string label)
        {
            var world = await factory.SeedPurchasesWorldAsync(label);
            _ = await factory.SeedPostingLedgerAsync(world.Tenant, 2024, DateTime.UtcNow.Year + 2);
            return new Scene(await factory.CreateBearerClientAsync(world.OwnerEmail), await factory.CreateBearerClientAsync(world.ReaderEmail));
        }

        public ValueTask DisposeAsync()
        {
            Client.Dispose();
            Reader.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
