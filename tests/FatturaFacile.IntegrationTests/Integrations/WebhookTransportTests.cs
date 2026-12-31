// <copyright file="WebhookTransportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Infrastructure.Integrations;

namespace FatturaFacile.IntegrationTests.Integrations;

/// <summary>
/// The addresses a webhook may reach and the transport that refuses every other one.
/// </summary>
public sealed class WebhookTransportTests
{
    private static readonly Dictionary<string, string> Headers = new(StringComparer.Ordinal) { ["X-Signature"] = "abc" };

    [Theory]
    [InlineData("8.8.8.8", true)]
    [InlineData("127.0.0.1", false)]
    [InlineData("10.0.0.1", false)]
    [InlineData("192.168.1.1", false)]
    [InlineData("169.254.1.1", false)]
    [InlineData("::ffff:8.8.8.8", true)]
    [InlineData("::ffff:10.0.0.1", false)]
    [InlineData("2606:4700:4700::1111", true)]
    [InlineData("2001:4860:4860::8888", true)]
    [InlineData("::1", false)]
    [InlineData("::", false)]
    [InlineData("fe80::1", false)]
    [InlineData("fc00::1", false)]
    [InlineData("ff02::1", false)]
    [InlineData("64:ff9b::808:808", false)]
    [InlineData("4000::1", false)]
    [InlineData("2001::1", false)]
    [InlineData("2001:db8::1", false)]
    [InlineData("2002:808:808::1", false)]
    public void Addresses_AreAllowedOnlyWhenPlainAndPublic(string address, bool expected) =>
        Assert.Equal(expected, WebhookAddressRules.IsAllowed(IPAddress.Parse(address)));

    [Theory]
    [InlineData("", false)]
    [InlineData(" ", false)]
    [InlineData("127.0.0.1", false)]
    [InlineData("8.8.8.8", true)]
    [InlineData("hook.invalid", false)]
    public async Task Hosts_AreCheckedByTheAddressesTheyResolveTo(string host, bool expected)
    {
        using var transport = new WebhookHttpTransport();

        Assert.Equal(expected, await transport.IsPublicHostAsync(host, default));
    }

    [Fact]
    public async Task AnOverlongHost_IsNotPublic()
    {
        using var transport = new WebhookHttpTransport();

        Assert.False(await transport.IsPublicHostAsync(new string('a', 300), default));
    }

    [Theory]
    [InlineData("http://127.0.0.1:9/hook", "Blocked: the host does not resolve to public addresses only.")]
    [InlineData("http://10.0.0.1/hook", "Blocked: the host does not resolve to public addresses only.")]
    [InlineData("http://hook.invalid/hook", "The endpoint could not be reached.")]
    public async Task Deliveries_ThatCannotConnect_ReportWhy(string url, string reason)
    {
        using var transport = new WebhookHttpTransport();

        var response = await transport.PostAsync(new Uri(url), "{}", Headers, default);

        Assert.Null(response.StatusCode);
        Assert.Null(response.Excerpt);
        Assert.Equal(reason, response.Error);
    }

    [Fact]
    public async Task ACancelledDelivery_IsNotReportedAsAFailure()
    {
        using var transport = new WebhookHttpTransport();
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => transport.PostAsync(new Uri("http://127.0.0.1/hook"), "{}", Headers, cancelled.Token));
    }

    [Fact]
    public async Task Arguments_AreRequired()
    {
        using var transport = new WebhookHttpTransport();
        var url = new Uri("http://127.0.0.1/hook");

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => transport.PostAsync(null!, "{}", Headers, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => transport.PostAsync(url, null!, Headers, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => transport.PostAsync(url, "{}", null!, default));
        _ = Assert.Throws<ArgumentNullException>(() => WebhookAddressRules.IsAllowed(null!));
    }

    [Fact]
    public void TheBlockedAddressFailure_CarriesAMessageAndItsCause()
    {
        var cause = new InvalidOperationException("cause");

        Assert.Equal("custom", new WebhookBlockedAddressException("custom").Message);
        Assert.Same(cause, new WebhookBlockedAddressException("custom", cause).InnerException);
    }
}
