// <copyright file="AssociationsMemberRecordsAndPaymentsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the member documents, fees, receipts, authorizations and payment callback (T2-8).</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsMemberRecordsAndPaymentsTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    private const string Area = "/api/v1/association-area";
    private const string Callback = "/api/v1/association-payments/callback";

    /// <summary>Documents, fees and receipts need the token and stay inside the caller's people.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Records_AreProtectedAndScoped()
    {
        var seed = await factory.SeedAssociationAsync();
        var other = await factory.SeedAssociationAsync();
        using var client = factory.CreateHttpsClient();

        foreach (var path in new[] { $"members/{seed.AdultId}/documents", $"members/{seed.AdultId}/fees", $"members/{seed.AdultId}/receipts" })
        {
            using var anonymous = await client.GetAsync($"{Area}/{path}");
            Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        }

        using var foreign = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{other.AdultId}/fees", seed.AreaToken);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);

        using var documents = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{seed.AdultId}/documents", seed.AreaToken);
        Assert.Equal(1, (await documents.DataAsync()).GetArrayLength());

        using var download = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{seed.AdultId}/documents/{seed.DocumentId}/download", seed.AreaToken);
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.StartsWith("%PDF", await download.Content.ReadAsStringAsync(), StringComparison.Ordinal);

        using var hidden = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{seed.AdultId}/documents/{seed.HiddenDocumentId}/download", seed.AreaToken);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        using var fees = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{seed.AdultId}/fees", seed.AreaToken);
        var data = await fees.DataAsync();
        Assert.Equal("settled", data.GetProperty("standing").GetString());
        Assert.Equal("green", data.GetProperty("color").GetString());
        Assert.Equal(1, data.GetProperty("assignments")[0].GetProperty("instalments").GetArrayLength());

        using var missing = await SendAsync(client, HttpMethod.Get, $"{Area}/receipts/{Guid.NewGuid()}/pdf", seed.AreaToken);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    /// <summary>A guardian signs once; a short name and a second signature are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SignAuthorization_IsAcceptedOnce()
    {
        var seed = await factory.SeedAssociationAsync();
        using var client = factory.CreateHttpsClient();
        var url = $"{Area}/members/{seed.MinorId}/authorizations/{seed.AuthorizationId}/sign";

        using var invalid = await SendAsync(client, HttpMethod.Post, url, seed.AreaToken, new { signed_name = "ab" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);

        using var own = await SendAsync(client, HttpMethod.Post, $"{Area}/members/{seed.AdultId}/authorizations/{seed.AuthorizationId}/sign", seed.AreaToken, new { signed_name = "Giulia Bianchi" });
        Assert.Equal(HttpStatusCode.NotFound, own.StatusCode);

        using var signed = await SendAsync(client, HttpMethod.Post, url, seed.AreaToken, new { signed_name = "Giulia Bianchi" });
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("signed", (await signed.DataAsync()).GetProperty("status").GetString());

        using var again = await SendAsync(client, HttpMethod.Post, url, seed.AreaToken, new { signed_name = "Giulia Bianchi" });
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
    }

    /// <summary>A signed confirmation pays the instalment once and issues a receipt; other calls change nothing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PaymentCallback_PaysOnceAndIssuesReceipt()
    {
        var seed = await factory.SeedAssociationAsync();
        var year = DateTime.UtcNow.Year;
        _ = await factory.SeedPostingLedgerAsync(seed.World.Tenant, year, year);
        using var client = factory.CreateHttpsClient();

        using var pay = await SendAsync(client, HttpMethod.Post, $"{Area}/instalments/{seed.InstalmentId}/pay", seed.AreaToken);
        var url = (await pay.DataAsync(HttpStatusCode.Created)).GetProperty("url").GetString()!;
        var reference = "local_" + Guid.Parse(url.Split('/')[^1]).ToString("N");

        using var unsigned = await PostCallbackAsync(client, JsonSerializer.Serialize(new { reference, amount = 120m }), "wrong");
        Assert.Equal(HttpStatusCode.Forbidden, unsigned.StatusCode);

        using var unknown = await PostCallbackAsync(client, JsonSerializer.Serialize(new { reference = "local_unknown", amount = 120m }));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var mismatch = await PostCallbackAsync(client, JsonSerializer.Serialize(new { reference, amount = 1m }));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);

        using var ignored = await PostCallbackAsync(client, "{}");
        Assert.Equal("ignored", (await ignored.DataAsync()).GetProperty("status").GetString());

        for (var attempt = 0; attempt < 2; attempt++)
        {
            using var paid = await PostCallbackAsync(client, JsonSerializer.Serialize(new { reference, amount = 120m }));
            Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
            Assert.Equal("paid", (await paid.DataAsync()).GetProperty("status").GetString());
        }

        using var receipts = await SendAsync(client, HttpMethod.Get, $"{Area}/members/{seed.AdultId}/receipts", seed.AreaToken);
        var rows = await receipts.DataAsync();
        Assert.Equal(1, rows.GetArrayLength());

        using var pdf = await SendAsync(client, HttpMethod.Get, $"{Area}/receipts/{rows[0].GetProperty("id").GetString()}/pdf", seed.AreaToken);
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, HttpMethod method, string url, string areaToken, object? body = null)
    {
        var request = new HttpRequestMessage(method, url);
        request.Headers.Add("X-Area-Token", areaToken);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> PostCallbackAsync(HttpClient client, string body, string secret = AssociationsFactory.WebhookSecret)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Callback) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add(LocalPaymentLinkGateway.SignatureHeader, LocalPaymentLinkGateway.Sign(body, secret));
        return client.SendAsync(request);
    }
}
