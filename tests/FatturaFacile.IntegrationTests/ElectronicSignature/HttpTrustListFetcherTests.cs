// <copyright file="HttpTrustListFetcherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014 // Test doubles: the clients wrap a scripted handler and live as long as the test.

using System.Net;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Infrastructure.ElectronicSignature;
using FatturaFacile.IntegrationTests.Networking;
using FatturaFacile.IntegrationTests.Sdi;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.ElectronicSignature;

/// <summary>The download of the trusted lists against a scripted publisher.</summary>
public sealed class HttpTrustListFetcherTests
{
    private const string Root = "https://lists.example.org/main.xml";

    [Fact]
    public async Task Fetch_FollowsThePublicPointersAndSkipsTheListsThatFail()
    {
        var main = List(
            "AQID",
            "https://lists.example.org/member.xml",
            "https://lists.example.org/member.xml",
            "https://lists.example.org/down.xml",
            Root,
            "http://lists.example.org/plain.xml",
            "https://10.0.0.1/private.xml",
            "https://localhost/local.xml");
        var handler = new RoutedHttpHandler(request => request.RequestUri!.AbsolutePath switch
        {
            "/main.xml" => Ok(main),
            "/member.xml" => Ok(List("BAUG")),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound),
        });

        var certificates = await Fetcher(handler).FetchAsync(SignatureTrustSources.Eu, default);

        Assert.Equal(["AQID", "BAUG"], certificates.Select(c => Convert.ToBase64String(c.Der.Span)));
        Assert.Equal(
            ["GET " + Root, "GET https://lists.example.org/member.xml", "GET https://lists.example.org/down.xml"],
            handler.Requests);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(-1, 1)]
    public async Task Fetch_StopsAtTheLargestNumberOfLists(int maximum, int requests)
    {
        var main = List("AQID", "https://lists.example.org/a.xml", "https://lists.example.org/b.xml");
        var handler = new RoutedHttpHandler(request => Ok(string.Equals(request.RequestUri!.AbsolutePath, "/main.xml", StringComparison.Ordinal) ? main : List("BAUG")));

        _ = await Fetcher(handler, o => o.MaxDocuments = maximum).FetchAsync(SignatureTrustSources.Eu, default);

        Assert.Equal(requests, handler.Requests.Count);
    }

    [Fact]
    public async Task Fetch_WithoutAnyQualifiedServiceFails()
    {
        var handler = new RoutedHttpHandler(request => string.Equals(request.RequestUri!.AbsolutePath, "/main.xml", StringComparison.Ordinal)
            ? Ok("<TrustServiceStatusList><OtherTSLPointer><TSLLocation>https://lists.example.org/a.xml</TSLLocation></OtherTSLPointer></TrustServiceStatusList>")
            : Ok("<html/>"));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Fetcher(handler).FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_empty", failure.Code);
        Assert.Contains("1 of 1 linked lists could not be read", failure.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("http://lists.example.org/main.xml")]
    [InlineData("main.xml")]
    public async Task Fetch_NeedsAnHttpsAddress(string? address)
    {
        var handler = new RoutedHttpHandler(_ => Ok(List("AQID")));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() =>
            Fetcher(handler, o => o.ChUrl = address).FetchAsync(SignatureTrustSources.Ch, default));

        Assert.Equal("signature_trust_list_not_configured", failure.Code);
        Assert.Empty(handler.Requests);
    }

    [Fact]
    public async Task Fetch_ReadsTheSwissListFromItsAddress()
    {
        var handler = new RoutedHttpHandler(_ => Ok(List("AQID")));

        var certificates = await Fetcher(handler, o => o.ChUrl = "https://lists.example.ch/tsl.xml").FetchAsync(SignatureTrustSources.Ch, default);

        Assert.Single(certificates);
        Assert.Equal(["GET https://lists.example.ch/tsl.xml"], handler.Requests);
    }

    [Fact]
    public async Task Fetch_AnErrorStatusIsUnreachable()
    {
        var handler = new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Fetcher(handler).FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_unreachable", failure.Code);
        Assert.Contains("503", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Fetch_ATransportFailureIsUnreachable()
    {
        var handler = new RoutedHttpHandler(_ => throw new HttpRequestException("no route"));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Fetcher(handler).FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_unreachable", failure.Code);
        Assert.Contains("no route", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Fetch_RefusesAListWhoseDeclaredLengthIsTooLarge()
    {
        var handler = new RoutedHttpHandler(_ => Ok(List("AQID")));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() =>
            Fetcher(handler, o => o.MaxBytes = 10).FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_too_large", failure.Code);
    }

    [Fact]
    public async Task Fetch_RefusesAListThatGrowsTooLargeWhileItStreams()
    {
        // A stream that cannot seek declares no length.
        var handler = new RoutedHttpHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StreamContent(new ScriptedStream(new string('a', 500))) });

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() =>
            Fetcher(handler, o => o.MaxBytes = 100).FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_too_large", failure.Code);
    }

    [Fact]
    public async Task Fetch_ASilentPublisherTimesOut()
    {
        var fetcher = Fetcher(AsyncHandler.Silent(), o => o.TimeoutSeconds = 0);

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => fetcher.FetchAsync(SignatureTrustSources.Eu, default));

        Assert.Equal("signature_trust_list_unreachable", failure.Code);
        Assert.Equal("The trusted list did not answer in time.", failure.Message);
    }

    [Fact]
    public async Task Fetch_ACancelledCallStaysCancelled()
    {
        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Fetcher(AsyncHandler.Silent()).FetchAsync(SignatureTrustSources.Eu, cancelled.Token));
    }

    [Theory]
    [InlineData("https://lists.example.org/", true)]
    [InlineData("https://8.8.8.8/", true)]
    [InlineData("https://172.32.0.1/", true)]
    [InlineData("https://[2001:db8::1]/", true)]
    [InlineData("http://lists.example.org/", false)]
    [InlineData("https://localhost/", false)]
    [InlineData("https://tsl.localhost/", false)]
    [InlineData("https://printer.local/", false)]
    [InlineData("https://127.0.0.1/", false)]
    [InlineData("https://0.0.0.0/", false)]
    [InlineData("https://0.1.2.3/", false)]
    [InlineData("https://10.1.2.3/", false)]
    [InlineData("https://172.16.0.1/", false)]
    [InlineData("https://192.168.1.1/", false)]
    [InlineData("https://169.254.169.254/", false)]
    [InlineData("https://[::1]/", false)]
    [InlineData("https://[::]/", false)]
    [InlineData("https://[fe80::1]/", false)]
    [InlineData("https://[fec0::1]/", false)]
    [InlineData("https://[fd00::1]/", false)]
    public void IsPublicHttps_AllowsOnlyPublicHttpsHosts(string address, bool allowed) =>
        Assert.Equal(allowed, HttpTrustListFetcher.IsPublicHttps(new Uri(address)));

    private static HttpTrustListFetcher Fetcher(HttpMessageHandler handler, Action<SignatureTrustListOptions>? configure = null)
    {
        var options = new SignatureTrustListOptions { EuUrl = Root };
        configure?.Invoke(options);
        return new HttpTrustListFetcher(new HttpClient(handler), Options.Create(options));
    }

    private static HttpResponseMessage Ok(string body) => new(HttpStatusCode.OK) { Content = new StringContent(body) };

    private static string List(string certificate, params string[] pointers) =>
        "<TrustServiceStatusList>"
        + string.Concat(pointers.Select(p => $"<OtherTSLPointer><TSLLocation>{p}</TSLLocation></OtherTSLPointer>"))
        + "<TrustServiceProvider><ServiceInformation><ServiceTypeIdentifier>http://uri.etsi.org/TrstSvc/Svctype/CA/QC</ServiceTypeIdentifier>"
        + $"<X509Certificate>{certificate}</X509Certificate>"
        + "<ServiceStatus>http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted</ServiceStatus></ServiceInformation></TrustServiceProvider></TrustServiceStatusList>";
}
