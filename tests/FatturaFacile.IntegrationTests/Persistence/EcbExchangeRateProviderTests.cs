// <copyright file="EcbExchangeRateProviderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EcbExchangeRateProviderTests
{
    private static readonly string Feed = string.Concat(
        "<gesmes:Envelope xmlns:gesmes=\"http://www.gesmes.org/xml/2002-08-01\" xmlns=\"http://www.ecb.int/vocabulary/2002-08-01/eurofxref\">",
        "<Cube>",
        "<Cube time=\"2026-12-04\"><Cube currency=\"USD\" rate=\"1.0500\"/></Cube>",
        "<Cube time=\"2026-12-05\">",
        "<Cube currency=\"USD\" rate=\"1.0800\"/>",
        "<Cube currency=\"CHF\" rate=\"0.9300\"/>",
        "<Cube currency=\"EUR\" rate=\"1\"/>",
        "<Cube currency=\"usd\" rate=\"1.1\"/>",
        "<Cube currency=\"GBP\" rate=\"0\"/>",
        "<Cube currency=\"JPY\" rate=\"abc\"/>",
        "<Cube rate=\"2\"/>",
        "</Cube>",
        "<Cube time=\"garbage\"><Cube currency=\"SEK\" rate=\"11\"/></Cube>",
        "</Cube>",
        "</gesmes:Envelope>");

    [Fact]
    public void Parse_KeepsTheLatestDayAndSkipsInvalidRows()
    {
        var quotes = EcbExchangeRateProvider.Parse(Feed);

        Assert.Equal(["USD", "CHF"], quotes.Select(q => q.Target));
        Assert.All(quotes, q => Assert.Equal("EUR", q.Source));
        Assert.Equal(1.08m, quotes[0].Rate);
    }

    [Theory]
    [InlineData("not xml")]
    [InlineData("<root/>")]
    [InlineData("""<!DOCTYPE x [<!ENTITY a "b">]><Cube time="2026-12-05"><Cube currency="USD" rate="1"/></Cube>""")]
    public void Parse_RejectsDocumentsWithoutAValidFeed(string xml)
    {
        var failure = Assert.Throws<UpstreamFailureException>(() => EcbExchangeRateProvider.Parse(xml));

        Assert.Equal("exchange_rate_feed_unavailable", failure.Code);
        Assert.StartsWith("Exchange-rate feed unavailable", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetRates_DownloadsAndParsesTheFeed()
    {
        var handler = new ScriptedHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Feed) });

        var quotes = await Provider(handler).GetRatesAsync(CancellationToken.None);

        Assert.Equal(2, quotes.Count);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task GetRates_RetriesTransientFailuresThenSucceeds()
    {
        var handler = new ScriptedHandler(call => call switch
        {
            1 => throw new HttpRequestException("boom"),
            2 => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(Feed) },
        });

        var quotes = await Provider(handler).GetRatesAsync(CancellationToken.None);

        Assert.Equal(2, quotes.Count);
        Assert.Equal(3, handler.Calls);
    }

    [Fact]
    public async Task GetRates_PermanentFailure_BecomesAnUpstreamFailure()
    {
        var handler = new ScriptedHandler(_ => new HttpResponseMessage(HttpStatusCode.BadGateway));

        var failure = await Assert.ThrowsAsync<UpstreamFailureException>(() => Provider(handler).GetRatesAsync(CancellationToken.None));

        Assert.Equal("exchange_rate_feed_unavailable", failure.Code);
        Assert.Equal(3, handler.Calls);
    }

    [Fact]
    public async Task GetRates_ATimeoutIsRetriedLikeAnyOtherTransientFailure()
    {
        var handler = new ScriptedHandler(_ => throw new TaskCanceledException("timeout"));

        await Assert.ThrowsAsync<UpstreamFailureException>(() => Provider(handler).GetRatesAsync(CancellationToken.None));

        Assert.Equal(3, handler.Calls);
    }

    [Fact]
    public async Task GetRates_ACancelledCallerIsNotRetried()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        var handler = new ScriptedHandler(_ => throw new OperationCanceledException(cancellation.Token));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Provider(handler).GetRatesAsync(cancellation.Token));

        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public void Options_HaveTheEcbDefaults()
    {
        var options = new EcbExchangeRateOptions();

        Assert.Equal("ExchangeRates:Ecb", EcbExchangeRateOptions.SectionName);
        Assert.StartsWith("https://www.ecb.europa.eu/", options.Url, StringComparison.Ordinal);
        Assert.Equal(5, options.TimeoutSeconds);
        Assert.Equal([300, 900, 2700], options.BackoffMilliseconds);
    }

    private static EcbExchangeRateProvider Provider(ScriptedHandler handler)
    {
        var options = new EcbExchangeRateOptions { Url = "https://feed.test/eurofxref.xml" };
        options.BackoffMilliseconds.Clear();
        options.BackoffMilliseconds.Add(1);
        options.BackoffMilliseconds.Add(1);
#pragma warning disable IDISP014 // The test client lives as long as the test.
        return new EcbExchangeRateProvider(new HttpClient(handler), Options.Create(options));
#pragma warning restore IDISP014
    }

    private sealed class ScriptedHandler(Func<int, HttpResponseMessage> script) : HttpMessageHandler
    {
        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(script(Calls));
        }
    }
}
