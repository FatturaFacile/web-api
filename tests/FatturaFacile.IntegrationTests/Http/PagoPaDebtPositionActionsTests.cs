// <copyright file="PagoPaDebtPositionActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Withdrawing a debt position, its payment notice, the message on the App IO and the values of PagoPA, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PagoPaDebtPositionActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Positions = PagoPaTestSupport.Root + "/debt-positions";
    private const string Configs = PagoPaTestSupport.Root + "/configs";

    /// <summary>A published position is withdrawn, its unpaid installments are cancelled, and withdrawing it again changes nothing.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Cancel_WithdrawsAPublishedPosition()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 4000, due_date = "2026-07-31" },
                new { amount_cents = 6000, due_date = "2026-08-31" },
            };
        });
        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { plan.Id() } });
        var publication = await published.HubDataAsync();

        using var cancelled = await client.PostJsonAsync($"{Positions}/{plan.Id()}/cancel", new { });
        using var again = await client.PostJsonAsync($"{Positions}/{plan.Id()}/cancel", new { });
        using var shown = await client.GetAtAsync($"{Positions}/{plan.Id()}");

        var data = await cancelled.HubDataAsync();
        Assert.Equal("published", publication[0].GetProperty("gpd_sync_status").GetString());
        Assert.Equal("cancelled", data.GetProperty("gpd_sync_status").GetString());
        Assert.All(data.GetProperty("installments").EnumerateArray(), i => Assert.Equal("cancelled", i.GetProperty("status").GetString()));
        Assert.Equal("cancelled", (await again.HubDataAsync()).GetProperty("gpd_sync_status").GetString());
        Assert.Equal("cancelled", (await shown.HubDataAsync()).GetProperty("gpd_sync_status").GetString());
        Assert.All(await factory.ReadInstallmentRowsAsync(Guid.Parse(plan.Id())), i => Assert.Equal(PagoPaInstallmentStatuses.Cancelled, i.Status));
    }

    /// <summary>A draft was never sent to GPD, so it is withdrawn without calling the services.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Cancel_WithdrawsADraftWithoutCallingTheServices()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaCancelDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync(body => body["provider"] = "http");
        var draft = await client.CreatePositionAsync(config);

        using var cancelled = await client.PostJsonAsync($"{Positions}/{draft.Id()}/cancel", new { });

        Assert.Equal("cancelled", (await cancelled.HubDataAsync()).GetProperty("gpd_sync_status").GetString());
    }

    /// <summary>A position that was paid, even in part, cannot be withdrawn, and an unknown one is not found.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Cancel_RefusesAPaidPosition()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaCancelPaid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = Guid.Parse(await client.CreateConfigAsync());
        var partly = await factory.AddPositionRowAsync(world.Tenant, config, p =>
        {
            p.PaidAmountCents = 100;
            p.PaymentStatus = PagoPaPaymentStatuses.PartiallyPaid;
            p.GpdSyncStatus = GpdSyncStatuses.Published;
        });
        var paid = await factory.AddPositionRowAsync(world.Tenant, config, p => p.PaymentStatus = PagoPaPaymentStatuses.PaidRt);

        using var partlyResponse = await client.PostJsonAsync($"{Positions}/{partly}/cancel", new { });
        using var paidResponse = await client.PostJsonAsync($"{Positions}/{paid}/cancel", new { });
        using var unknown = await client.PostJsonAsync($"{Positions}/{Guid.NewGuid()}/cancel", new { });

        Assert.Equal(HttpStatusCode.Conflict, partlyResponse.StatusCode);
        Assert.Equal("pagopa_cancel_not_allowed", (await partlyResponse.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, paidResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("published", (await factory.ReadPositionRowAsync(partly)).GpdSyncStatus);
    }

    /// <summary>When the services do not withdraw the position, it stays as it was and the answer is a bad gateway.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Cancel_KeepsThePositionWhenTheServicesFail()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaCancelFails");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { position.Id() } });
        _ = await published.HubDataAsync();
        using var switched = await client.PutJsonAsync($"{Configs}/{config}", new { provider = "http" });
        _ = await switched.HubDataAsync();

        using var cancelled = await client.PostJsonAsync($"{Positions}/{position.Id()}/cancel", new { });

        Assert.Equal(HttpStatusCode.BadGateway, cancelled.StatusCode);
        Assert.Equal("pagopa_cancel_failed", (await cancelled.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("published", (await factory.ReadPositionRowAsync(Guid.Parse(position.Id()))).GpdSyncStatus);
    }

    /// <summary>The payment notice is a PDF, and its file name is recorded on the position.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Notice_RendersThePaymentNoticeAsAPdf()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaNotice");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var position = await client.CreatePositionAsync(config);
        var plan = await client.CreatePositionAsync(config, body =>
        {
            body["amount_cents"] = 10000;
            body["installments"] = new object[]
            {
                new { amount_cents = 4000, due_date = "2026-07-31" },
                new { amount_cents = 6000, due_date = "2026-08-31" },
            };
        });

        using var notice = await client.GetAtAsync($"{Positions}/{position.Id()}/notice");
        using var planNotice = await client.GetAtAsync($"{Positions}/{plan.Id()}/notice");
        using var again = await client.GetAtAsync($"{Positions}/{position.Id()}/notice");
        using var unknown = await client.GetAtAsync($"{Positions}/{Guid.NewGuid()}/notice");
        using var shown = await client.GetAtAsync($"{Positions}/{position.Id()}");

        Assert.Equal(HttpStatusCode.OK, notice.StatusCode);
        Assert.Equal("application/pdf", notice.Content.Headers.ContentType?.MediaType);
        var bytes = await notice.Content.ReadAsByteArrayAsync();
        Assert.StartsWith("%PDF-", System.Text.Encoding.Latin1.GetString(bytes, 0, 5), StringComparison.Ordinal);
        Assert.Contains("Avviso di pagamento pagoPA", System.Text.Encoding.Latin1.GetString(bytes), StringComparison.Ordinal);
        Assert.Contains("Rata 2", System.Text.Encoding.Latin1.GetString(await planNotice.Content.ReadAsByteArrayAsync()), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await shown.HubDataAsync()).GetProperty("has_notice_pdf").GetBoolean());
        Assert.Contains("pagopa-notice-", notice.Content.Headers.ContentDisposition?.FileName, StringComparison.Ordinal);
    }

    /// <summary>The debtor of a published position is told on the App IO once; a draft, or a debtor the App IO does not know, is not.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task NotifyAppIo_TellsTheDebtorOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaNotify");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await client.CreateConfigAsync();
        var told = await client.CreatePositionAsync(config);
        var draft = await client.CreatePositionAsync(config);
        var unknownDebtor = await client.CreatePositionAsync(config, body => body["debtor_fiscal_code"] = "RSSMRA80A01H501X");
        using var published = await client.PostJsonAsync(Positions + "/publish-batch", new { config_id = config, ids = new[] { told.Id(), unknownDebtor.Id() } });
        _ = await published.HubDataAsync();

        using var first = await client.PostJsonAsync($"{Positions}/{told.Id()}/notify-app-io", new { });
        using var second = await client.PostJsonAsync($"{Positions}/{told.Id()}/notify-app-io", new { });
        using var notPublished = await client.PostJsonAsync($"{Positions}/{draft.Id()}/notify-app-io", new { });
        using var refused = await client.PostJsonAsync($"{Positions}/{unknownDebtor.Id()}/notify-app-io", new { });
        using var unknown = await client.PostJsonAsync($"{Positions}/{Guid.NewGuid()}/notify-app-io", new { });

        var message = (await first.HubDataAsync()).GetProperty("app_io_message_id").GetString();
        Assert.StartsWith("SBX-IO-", message, StringComparison.Ordinal);
        Assert.Equal(message, (await second.HubDataAsync()).GetProperty("app_io_message_id").GetString());
        Assert.Equal(JsonValueKind.Null, (await notPublished.HubDataAsync()).GetProperty("app_io_message_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, (await refused.HubDataAsync()).GetProperty("app_io_message_id").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>The values of the screens are listed with the companies of the tenant.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Dictionary_ListsTheValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaDictionary");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var company = await factory.AddPagoPaCompanyAsync(world.Tenant);

        using var response = await client.GetAtAsync(PagoPaTestSupport.Root + "/dictionary");

        var data = await response.HubDataAsync();
        Assert.Equal(["0", "1", "2", "3"], Strings(data, "aux_digits"));
        Assert.Contains("pending_publish", Strings(data, "gpd_statuses"));
        Assert.Contains("reconciled_fdr", Strings(data, "payment_statuses"));
        Assert.Equal(["imported", "matched_iur", "discrepancy", "reconciled_ledger"], Strings(data, "fdr_statuses"));
        Assert.Equal(["unpaid", "paid", "cancelled", "expired"], Strings(data, "installment_statuses"));
        Assert.Equal(["rest", "soap"], Strings(data, "transports"));
        Assert.Equal(["sandbox", "http"], Strings(data, "providers"));
        Assert.Equal(["primary", "secondary", "tefa"], Strings(data, "split_kinds"));
        Assert.Contains(data.GetProperty("companies").EnumerateArray(), c => string.Equals(c.GetProperty("id").GetString(), company.ToString(), StringComparison.Ordinal));
    }

    /// <summary>The routes need the PagoPA module and a signed in user.</summary>
    /// <returns>A task that completes when the test has run.</returns>
    [Fact]
    public async Task Routes_NeedTheModuleAndASession()
    {
        var world = await factory.SeedInvoicingWorldAsync("PagoPaActionsAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await owner.CreateConfigAsync();
        var position = await owner.CreatePositionAsync(config);
        using var denied = await factory.CreateBearerClientAsync(await factory.AddPagoPaDeniedMemberAsync(world.Tenant));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = position.Id();

        using var cancel = await denied.PostJsonAsync($"{Positions}/{id}/cancel", new { });
        using var notice = await denied.GetAtAsync($"{Positions}/{id}/notice");
        using var notify = await denied.PostJsonAsync($"{Positions}/{id}/notify-app-io", new { });
        using var dictionary = await denied.GetAtAsync(PagoPaTestSupport.Root + "/dictionary");
        using var anonymousNotice = await anonymous.GetAtAsync($"{Positions}/{id}/notice");
        using var anonymousDictionary = await anonymous.GetAtAsync(PagoPaTestSupport.Root + "/dictionary");

        Assert.Equal(HttpStatusCode.Forbidden, cancel.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notify.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, dictionary.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousNotice.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousDictionary.StatusCode);
    }

    private static string[] Strings(JsonElement data, string name) => [.. data.GetProperty(name).EnumerateArray().Select(e => e.GetString()!)];
}
