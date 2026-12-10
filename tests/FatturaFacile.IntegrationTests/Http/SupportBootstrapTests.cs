// <copyright file="SupportBootstrapTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The bootstrap of the support account: a secret in a header, the account created once and its credentials mailed.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class SupportBootstrapTests(SupportBootstrapApiFactory factory) : IClassFixture<SupportBootstrapApiFactory>
{
    private const string Route = "/api/v1/system/bootstrap-support";
    private const string Header = "X-Bootstrap-Secret";
    private const string SupportEmail = "support@fatturafacile.eu";

    [Fact]
    public async Task Bootstrap_RefusesACallerWithoutTheSecret()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var none = await client.GetAsync(new Uri(Route, UriKind.Relative));
        using var wrong = await SendAsync(client, "not-the-secret");
        using var empty = await SendAsync(client, string.Empty);

        Assert.All([none, wrong, empty], r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        var problem = await none.ReadJsonAsync();
        Assert.Equal("bootstrap_secret_required", problem.GetProperty("code").GetString());
        Assert.False(problem.GetProperty("success").GetBoolean());
    }

    [Fact]
    public async Task Bootstrap_CreatesTheSupportAccountOnce_AndMailsItsPassword()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var first = await SendAsync(client, SupportBootstrapApiFactory.Secret);
        var created = await first.ReadJsonAsync();
        using var second = await SendAsync(client, SupportBootstrapApiFactory.Secret);
        var existing = await second.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var data = created.GetProperty("data");
        Assert.True(data.GetProperty("created").GetBoolean());
        Assert.True(data.GetProperty("email_dispatched").GetBoolean());
        Assert.Equal(SupportEmail, data.GetProperty("email").GetString());
        Assert.True(data.GetProperty("user").GetProperty("is_active").GetBoolean());
        Assert.Equal("Support FatturaFacile", data.GetProperty("user").GetProperty("name").GetString());
        Assert.DoesNotContain("password", created.GetRawText(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.False(existing.GetProperty("data").GetProperty("created").GetBoolean());
        Assert.False(existing.GetProperty("data").GetProperty("email_dispatched").GetBoolean());
        Assert.Equal(data.GetProperty("user").GetProperty("id").GetString(), existing.GetProperty("data").GetProperty("user").GetProperty("id").GetString());

        var mails = factory.Mailer.To(SupportEmail, AuthMailKind.SupportBootstrapped);
        var mail = Assert.Single(mails);
        Assert.Equal(24, mail.Token.Length);
        Assert.Equal("Support FatturaFacile", mail.ToName);
    }

    [Fact]
    public async Task Bootstrap_StaysClosedWhenNoSecretIsConfigured()
    {
        await using var closed = new ApiFactory();
        using var client = closed.CreateHttpsClient(handleCookies: false);

        using var response = await SendAsync(client, "anything");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string secret)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, Route);
        request.Headers.Add(Header, secret);
        return client.SendAsync(request);
    }
}
