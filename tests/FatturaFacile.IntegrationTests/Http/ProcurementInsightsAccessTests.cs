// <copyright file="ProcurementInsightsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementInsightsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementInsightsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly Guid Id = Guid.NewGuid();

    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var statuses = await SendAsync(anonymous, [.. Reads(), .. Writes()]);

        Assert.Equal(16, statuses.Length);
        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("InsDenied");
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var statuses = await SendAsync(denied, [.. Reads(), .. Writes()]);

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.Forbidden, status));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("InsReader");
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

        Assert.Equal(6, statuses.Length);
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
        (HttpMethod.Get, $"{AnalyticsRoot}/spend", null),
        (HttpMethod.Get, $"{AnalyticsRoot}/open-orders", null),
        (HttpMethod.Get, $"{AnalyticsRoot}/price-variance", null),
        (HttpMethod.Get, $"{DocumentFlowRoot}/purchase_order/{Id}", null),
        (HttpMethod.Get, EvaluationsRoot, null),
        (HttpMethod.Get, $"{OffersRoot}?sku=SKU-1", null),
        (HttpMethod.Get, SuggestionsRoot, null),
        (HttpMethod.Get, $"{SrmRoot}/dashboard", null),
        (HttpMethod.Get, $"{SrmRoot}/scorecards", null),
        (HttpMethod.Get, $"{SupplierDocumentsRoot}/expiring", null),
    ];

    private static (HttpMethod Method, string Path, object? Body)[] Writes() =>
    [
        (HttpMethod.Post, PriceChecksRoot, new { purchase_order_id = Id, lines = Array.Empty<object>() }),
        (HttpMethod.Post, $"{SuggestionsRoot}/generate", new { }),
        (HttpMethod.Post, $"{SuggestionsRoot}/convert", new { suggestion_ids = new[] { Id } }),
        (HttpMethod.Post, $"{SuggestionsRoot}/{Id}/dismiss", new { }),
        (HttpMethod.Delete, $"{SupplierDocumentsRoot}/{Id}", null),
        (HttpMethod.Post, $"{QualificationsRoot}/expire", new { }),
    ];
}
