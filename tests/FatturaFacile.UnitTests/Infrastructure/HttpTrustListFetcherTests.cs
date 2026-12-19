// <copyright file="HttpTrustListFetcherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014

using System.Net;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.ElectronicSignature;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The reader of the trusted lists: the XML of a list, the pointers it follows and the limits of the download.</summary>
public sealed class HttpTrustListFetcherTests
{
    private const string Ca = "http://uri.etsi.org/TrstSvc/Svctype/CA/QC";
    private const string Granted = "http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted";

    /// <summary>Only qualified services that are in force give certificates, and the pointers to XML lists are read.</summary>
    [Fact]
    public void Parser_KeepsTheQualifiedServicesInForce()
    {
        using var ca = SignatureTestCertificates.SelfSigned("QCA");
        using var timestamp = SignatureTestCertificates.SelfSigned("TSA");
        using var withdrawn = SignatureTestCertificates.SelfSigned("Withdrawn");
        using var other = SignatureTestCertificates.SelfSigned("Other");
        var xml = Tsl(
            [
                (Ca, Granted, ca.RawData),
                ("http://uri.etsi.org/TrstSvc/Svctype/TSA/QTST", "http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/recognisedatnationallevel", timestamp.RawData),
                (Ca, "http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/withdrawn", withdrawn.RawData),
                ("http://uri.etsi.org/TrstSvc/Svctype/CA/PKC", Granted, other.RawData),
            ],
            ("https://tsl.example.test/de.xml", "application/vnd.etsi.tsl+xml"),
            ("https://tsl.example.test/de.pdf", "application/pdf"),
            ("https://tsl.example.test/it.xml", null),
            ("not an address", "application/xml"));

        var document = TrustListParser.Parse(new MemoryStream(Encoding.UTF8.GetBytes(xml)));

        Assert.Equal(2, document.Certificates.Count);
        Assert.Equal("Provider", document.Certificates[0].ProviderName);
        Assert.Equal(Ca, document.Certificates[0].ServiceType);
        Assert.Equal([new Uri("https://tsl.example.test/de.xml"), new Uri("https://tsl.example.test/it.xml")], document.Pointers);
    }

    /// <summary>A service whose certificate is not base 64 is skipped, and a provider without name has none.</summary>
    [Fact]
    public void Parser_SkipsUnreadableCertificatesAndNamelessProviders()
    {
        const string xml = "<TrustServiceStatusList xmlns=\"http://uri.etsi.org/02231/v2#\"><TrustServiceProviderList><TrustServiceProvider><TSPServices><TSPService><ServiceInformation>"
            + "<ServiceTypeIdentifier>http://uri.etsi.org/TrstSvc/Svctype/CA/QC</ServiceTypeIdentifier><ServiceStatus>http://uri.etsi.org/TrstSvc/TrustedList/Svcstatus/granted</ServiceStatus>"
            + "<ServiceDigitalIdentity><DigitalId><X509Certificate>@@@</X509Certificate></DigitalId><DigitalId><X509Certificate> </X509Certificate></DigitalId></ServiceDigitalIdentity>"
            + "</ServiceInformation></TSPService></TSPServices></TrustServiceProvider></TrustServiceProviderList></TrustServiceStatusList>";

        var document = TrustListParser.Parse(new MemoryStream(Encoding.UTF8.GetBytes(xml)));

        Assert.Empty(document.Certificates);
        Assert.Empty(document.Pointers);
    }

    /// <summary>Anything that is not a well formed trusted list is refused, a DTD included.</summary>
    [Fact]
    public void Parser_RefusesWhatIsNotATrustedList()
    {
        Assert.Equal("signature_trust_list_invalid", Assert.Throws<UpstreamFailureException>(() => TrustListParser.Parse(new MemoryStream("<a>"u8.ToArray()))).Code);
        Assert.Equal("signature_trust_list_invalid", Assert.Throws<UpstreamFailureException>(() => TrustListParser.Parse(new MemoryStream("<html/>"u8.ToArray()))).Code);
        Assert.Equal("signature_trust_list_invalid", Assert.Throws<UpstreamFailureException>(() => TrustListParser.Parse(new MemoryStream("<!DOCTYPE a [<!ENTITY b \"c\">]><a/>"u8.ToArray()))).Code);
        _ = Assert.Throws<ArgumentNullException>(() => TrustListParser.Parse(null!));
    }

    /// <summary>The list of lists leads to the national lists; a pointer that is insecure, local, private, repeated or broken is not followed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fetch_FollowsTheSafePointersAndSkipsTheFailingOnes()
    {
        using var first = SignatureTestCertificates.SelfSigned("First");
        using var second = SignatureTestCertificates.SelfSigned("Second");
        using var rootCertificate = SignatureTestCertificates.SelfSigned("Root");
        var handler = new StubHandler();
        handler.Add("https://lotl.example.test/lotl.xml", Tsl(
            [(Ca, Granted, rootCertificate.RawData)],
            ("https://tsl.example.test/a.xml", null),
            ("https://tsl.example.test/a.xml", null),
            ("https://tsl.example.test/b.xml", null),
            ("https://tsl.example.test/down.xml", null),
            ("https://lotl.example.test/lotl.xml", null),
            ("http://tsl.example.test/plain.xml", null),
            ("https://localhost/x.xml", null),
            ("https://10.0.0.5/x.xml", null),
            ("https://tsl.example.test/overflow.xml", null)));
        handler.Add("https://tsl.example.test/a.xml", Tsl([(Ca, Granted, first.RawData)]));
        handler.Add("https://tsl.example.test/b.xml", Tsl([(Ca, Granted, second.RawData)]));
        handler.Add("https://tsl.example.test/down.xml", string.Empty, HttpStatusCode.InternalServerError);
        using var client = new HttpClient(handler);
        var fetcher = new HttpTrustListFetcher(client, Options.Create(new SignatureTrustListOptions { EuUrl = "https://lotl.example.test/lotl.xml", MaxDocuments = 3 }));

        var certificates = await fetcher.FetchAsync("eu", default);

        Assert.Equal(3, certificates.Count);
        Assert.DoesNotContain(handler.Requested, url => url.Contains("plain", StringComparison.Ordinal) || url.Contains("localhost", StringComparison.Ordinal) || url.Contains("10.0.0.5", StringComparison.Ordinal) || url.Contains("overflow", StringComparison.Ordinal));
        Assert.Single(handler.Requested, url => url.Contains("a.xml", StringComparison.Ordinal));
    }

    /// <summary>The Swiss list is read on its own address, and without one the synchronisation says so.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fetch_NeedsAnHttpsAddress()
    {
        using var certificate = SignatureTestCertificates.SelfSigned("Swiss");
        var handler = new StubHandler();
        handler.Add("https://ch.example.test/tsl.xml", Tsl([(Ca, Granted, certificate.RawData)]));
        using var client = new HttpClient(handler);
        var configured = new HttpTrustListFetcher(client, Options.Create(new SignatureTrustListOptions { ChUrl = "https://ch.example.test/tsl.xml" }));
        var missing = new HttpTrustListFetcher(client, Options.Create(new SignatureTrustListOptions()));
        var plain = new HttpTrustListFetcher(client, Options.Create(new SignatureTrustListOptions { EuUrl = "http://insecure.example.test/lotl.xml" }));

        Assert.Single(await configured.FetchAsync("ch", default));
        Assert.Equal("signature_trust_list_not_configured", (await Assert.ThrowsAsync<UpstreamFailureException>(() => missing.FetchAsync("ch", default))).Code);
        Assert.Equal("signature_trust_list_not_configured", (await Assert.ThrowsAsync<UpstreamFailureException>(() => plain.FetchAsync("eu", default))).Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => configured.FetchAsync(null!, default));
    }

    /// <summary>A list with no qualified service, an answer that is not a success, one that is too large, one that is not XML, a failing connection and a slow one all fail.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fetch_FailsWhenTheListCannotBeUsed()
    {
        var handler = new StubHandler();
        handler.Add("https://t.example.test/empty.xml", Tsl([]));
        handler.Add("https://t.example.test/error.xml", string.Empty, HttpStatusCode.ServiceUnavailable);
        handler.Add("https://t.example.test/big.xml", new string('a', 2000));
        handler.Add("https://t.example.test/html.xml", "<html/>");
        handler.AddStream("https://t.example.test/stream.xml", 3000);
        handler.AddFailure("https://t.example.test/network.xml", new HttpRequestException("no route"));
        handler.AddSlow("https://t.example.test/slow.xml");

        Assert.Equal("signature_trust_list_empty", (await Fail(handler, "empty")).Code);
        Assert.Equal("signature_trust_list_unreachable", (await Fail(handler, "error")).Code);
        Assert.Equal("signature_trust_list_too_large", (await Fail(handler, "big")).Code);
        Assert.Equal("signature_trust_list_too_large", (await Fail(handler, "stream")).Code);
        Assert.Equal("signature_trust_list_invalid", (await Fail(handler, "html")).Code);
        Assert.Equal("signature_trust_list_unreachable", (await Fail(handler, "network")).Code);
        Assert.Equal("signature_trust_list_unreachable", (await Fail(handler, "slow")).Code);
    }

    /// <summary>A cancelled request is not turned into a failure of the list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Fetch_ACancelledRequestStaysCancelled()
    {
        var handler = new StubHandler();
        handler.AddSlow("https://t.example.test/slow.xml");
        using var client = new HttpClient(handler);
        var fetcher = new HttpTrustListFetcher(client, Options.Create(new SignatureTrustListOptions { EuUrl = "https://t.example.test/slow.xml" }));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        _ = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => fetcher.FetchAsync("eu", cancellation.Token));
    }

    /// <summary>Only HTTPS addresses of public hosts may be called.</summary>
    [Fact]
    public void IsPublicHttps_RefusesLocalAndPrivateAddresses()
    {
        foreach (var good in new[] { "https://example.com/a.xml", "https://8.8.8.8/a.xml", "https://172.32.0.1/a", "https://[2001:4860:4860::8888]/a" })
        {
            Assert.True(HttpTrustListFetcher.IsPublicHttps(new Uri(good)), good);
        }

        foreach (var bad in new[] { "http://example.com/a", "https://localhost/a", "https://app.localhost/a", "https://printer.local/a", "https://127.0.0.1/a", "https://10.1.2.3/a", "https://172.16.0.1/a", "https://192.168.1.1/a", "https://169.254.1.1/a", "https://0.0.0.0/a", "https://[::1]/a", "https://[fe80::1]/a", "https://[fd00::1]/a", "https://[::]/a" })
        {
            Assert.False(HttpTrustListFetcher.IsPublicHttps(new Uri(bad)), bad);
        }

        _ = Assert.Throws<ArgumentNullException>(() => HttpTrustListFetcher.IsPublicHttps(null!));
    }

    private static string Tsl(IEnumerable<(string Type, string Status, byte[] Certificate)> services, params (string Url, string? Mime)[] pointers)
    {
        var builder = new StringBuilder("""<TrustServiceStatusList xmlns="http://uri.etsi.org/02231/v2#"><SchemeInformation><PointersToOtherTSL>""");
        foreach (var (url, mime) in pointers)
        {
            _ = builder.Append("<OtherTSLPointer><TSLLocation>").Append(url).Append("</TSLLocation>");
            if (mime is not null)
            {
                _ = builder.Append("<AdditionalInformation><OtherInformation><MimeType xmlns=\"http://uri.etsi.org/02231/v2/additionaltypes#\">").Append(mime).Append("</MimeType></OtherInformation></AdditionalInformation>");
            }

            _ = builder.Append("</OtherTSLPointer>");
        }

        _ = builder.Append("</PointersToOtherTSL></SchemeInformation><TrustServiceProviderList><TrustServiceProvider><TSPInformation><TSPName><Name xml:lang=\"en\">Provider</Name></TSPName></TSPInformation><TSPServices>");
        foreach (var (type, status, certificate) in services)
        {
            _ = builder.Append("<TSPService><ServiceInformation><ServiceTypeIdentifier>").Append(type).Append("</ServiceTypeIdentifier><ServiceStatus>").Append(status)
                .Append("</ServiceStatus><ServiceDigitalIdentity><DigitalId><X509Certificate>").Append(Convert.ToBase64String(certificate)).Append("</X509Certificate></DigitalId></ServiceDigitalIdentity></ServiceInformation></TSPService>");
        }

        return builder.Append("</TSPServices></TrustServiceProvider></TrustServiceProviderList></TrustServiceStatusList>").ToString();
    }

    private static async Task<UpstreamFailureException> Fail(StubHandler handler, string name)
    {
        using var client = new HttpClient(handler, disposeHandler: false);
        var options = new SignatureTrustListOptions { EuUrl = $"https://t.example.test/{name}.xml", MaxBytes = 1000, TimeoutSeconds = 1 };
        return await Assert.ThrowsAsync<UpstreamFailureException>(() => new HttpTrustListFetcher(client, Options.Create(options)).FetchAsync("eu", default));
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Dictionary<string, Func<HttpResponseMessage>> _routes = [with(StringComparer.Ordinal)];

        public List<string> Requested { get; } = [];

        public void Add(string url, string body, HttpStatusCode status = HttpStatusCode.OK) =>
            _routes[url] = () => new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, "application/xml") };

        public void AddStream(string url, int length) =>
            _routes[url] = () => new HttpResponseMessage(HttpStatusCode.OK) { Content = new UnknownLengthContent(length) };

        public void AddFailure(string url, Exception exception) => _routes[url] = () => throw exception;

        public void AddSlow(string url) => _routes[url] = () => throw new TimeoutException();

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            Requested.Add(url);
            var route = _routes[url];
            try
            {
                return route();
            }
            catch (TimeoutException)
            {
                await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
                throw;
            }
        }
    }

    private sealed class UnknownLengthContent(int size) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) => stream.WriteAsync(new byte[size]).AsTask();

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return false;
        }
    }
}
