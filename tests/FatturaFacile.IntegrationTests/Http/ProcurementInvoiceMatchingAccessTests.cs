// <copyright file="ProcurementInvoiceMatchingAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementInvoiceMatchingAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid Id = Guid.NewGuid();

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAsync(anonymous, [.. Reads(), .. Writes()]);

        Assert.Equal(20, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchDenied");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAsync(denied, [.. Reads(), .. Writes()]);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("MatchReader");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var reads = await SendAsync(reader, Reads());
        var writes = await SendAsync(reader, Writes());

        Assert.All(reads, status => Assert.NotEqual(HttpStatusCode.Forbidden, status));
        Assert.All(writes, status => Assert.Equal(HttpStatusCode.Forbidden, status));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        var statuses = await SendAsync(client, Writes());

        Assert.Equal(12, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(419, (int)status));
    }

    private static async Task<HttpStatusCode[]> SendAsync(HttpClient client, (HttpMethod Method, string Path, object? Body)[] endpoints)
    {
        var statuses = new List<HttpStatusCode>();
        foreach (var (method, path, body) in endpoints)
        {
            using var request = new HttpRequestMessage(method, path);
            if (body is not null)
            {
                request.Content = JsonContent.Create(body);
            }

            using var response = await client.SendAsync(request);
            statuses.Add(response.StatusCode);
        }

        return [.. statuses];
    }

    private static (HttpMethod Method, string Path, object? Body)[] Reads() =>
    [
        (HttpMethod.Get, $"{MatchingRoot}/runs", null),
        (HttpMethod.Get, $"{MatchingRoot}/runs/{Id}", null),
        (HttpMethod.Get, $"{MatchingRoot}/runs/{Id}/gr-ir", null),
        (HttpMethod.Get, $"{MatchingRoot}/summary", null),
        (HttpMethod.Get, $"{MatchingRoot}/invoices/{Id}/history", null),
        (HttpMethod.Get, RulesRoot, null),
        (HttpMethod.Get, ThreeWayRoot, null),
        (HttpMethod.Get, $"{InvoicesRoot}/{Id}/approval", null),
    ];

    private static (HttpMethod Method, string Path, object? Body)[] Writes() =>
    [
        (HttpMethod.Post, $"{MatchingRoot}/run", new { passive_invoice_id = Id }),
        (HttpMethod.Post, $"{MatchingRoot}/batch-run", new { }),
        (HttpMethod.Post, $"{MatchingRoot}/runs/{Id}/request-credit-note", new { reason = "Wrong price" }),
        (HttpMethod.Post, $"{MatchingRoot}/runs/{Id}/rematch", new { reason = "Corrected" }),
        (HttpMethod.Post, $"{MatchingRoot}/runs/{Id}/partial-resolution", new { reason = "Accept", line_ids = new[] { Id } }),
        (HttpMethod.Post, $"{MatchingRoot}/runs/{Id}/override", new { reason = "Approved by the buyer" }),
        (HttpMethod.Post, RulesRoot, new { name = "Rule", scope = "tenant", price_tolerance_percent = 1, price_tolerance_amount = 1 }),
        (HttpMethod.Put, $"{RulesRoot}/{Id}", new { name = "Rule", scope = "tenant", price_tolerance_percent = 1, price_tolerance_amount = 1 }),
        (HttpMethod.Delete, $"{RulesRoot}/{Id}", null),
        (HttpMethod.Post, $"{ThreeWayRoot}/execute", new { purchase_order_id = Id, purchase_receipt_id = Id, passive_invoice_id = Id, invoice_total_amount = 1 }),
        (HttpMethod.Post, $"{ThreeWayRoot}/{Id}/approve-variance", new { reason = "Approved" }),
        (HttpMethod.Post, $"{InvoicesRoot}/{Id}/submit-approval", new { }),
    ];
}
