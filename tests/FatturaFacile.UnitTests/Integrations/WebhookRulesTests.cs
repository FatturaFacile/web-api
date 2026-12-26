// <copyright file="WebhookRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Infrastructure.Integrations;

namespace FatturaFacile.UnitTests.Integrations;

/// <summary>The URL, address, signature and retry rules of the webhooks; nothing is sent.</summary>
public sealed class WebhookRulesTests
{
    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("10.1.2.3")]
    [InlineData("172.16.0.1")]
    [InlineData("192.168.1.1")]
    [InlineData("169.254.169.254")]
    [InlineData("100.64.0.1")]
    [InlineData("0.0.0.0")]
    [InlineData("224.0.0.1")]
    [InlineData("::1")]
    [InlineData("::ffff:10.0.0.1")]
    [InlineData("fe80::1")]
    [InlineData("fd00::1")]
    [InlineData("64:ff9b::a00:1")]
    [InlineData("2002:a00:1::")]
    [InlineData("2001:0:1::1")]
    [InlineData("::10.0.0.1")]
    public void NonPublicAddressesAreRefused(string address) => Assert.False(WebhookAddressRules.IsAllowed(IPAddress.Parse(address)));

    [Theory]
    [InlineData("8.8.8.8")]
    [InlineData("2606:4700:4700::1111")]
    public void PublicAddressesAreAccepted(string address) => Assert.True(WebhookAddressRules.IsAllowed(IPAddress.Parse(address)));

    [Theory]
    [InlineData("https://example.com/in", true)]
    [InlineData("https://example.com:8443/in", true)]
    [InlineData("http://example.com/in", false)]
    [InlineData("https://user:pw@example.com/", false)]
    [InlineData("https://example.com:80/", false)]
    [InlineData("ftp://example.com/", false)]
    [InlineData("", false)]
    public void UrlShapeIsChecked(string url, bool accepted) => Assert.Equal(accepted, WebhookUrlRules.Problem(url, out _) is null);

    [Fact]
    public async Task TransportRefusesLoopbackAtConnectTime()
    {
        using var transport = new WebhookHttpTransport();

        var response = await transport.PostAsync(
            new Uri("https://127.0.0.1:9443/"), "{}", new Dictionary<string, string>(StringComparer.Ordinal), CancellationToken.None);

        Assert.Null(response.StatusCode);
        Assert.StartsWith("Blocked", response.Error, StringComparison.Ordinal);
        Assert.False(await transport.IsPublicHostAsync("127.0.0.1", CancellationToken.None));
        Assert.False(await transport.IsPublicHostAsync(" ", CancellationToken.None));
    }

    [Fact]
    public void SignaturesCoverTimestampAndBodyForEverySecret()
    {
        var expected = Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes("b"), "1.{}"u8));

        var header = WebhookSigner.Header(1, "{}", ["a", "b"]);

        Assert.StartsWith("t=1,v1=", header, StringComparison.Ordinal);
        Assert.EndsWith("v1=" + expected, header, StringComparison.Ordinal);
        Assert.Equal(2, WebhookSigner.PlainHeader("{}", ["a", "b"]).Split(',').Length);
    }

    [Fact]
    public void BackoffDoublesUpToTheCeiling()
    {
        Assert.Equal(30, WebhookPolicy.BackoffSeconds(1));
        Assert.Equal(120, WebhookPolicy.BackoffSeconds(3));
        Assert.Equal(WebhookPolicy.BackoffMaxSeconds, WebhookPolicy.BackoffSeconds(40));
    }
}
