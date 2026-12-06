// <copyright file="EcbExchangeRateProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Settings.ExchangeRates;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Settings;

/// <summary>
/// Reads the daily euro reference rates of the European Central Bank (the "eurofxref" XML), retrying with a backoff. The
/// rates of the latest day of the feed are returned as EUR to currency quotes.
/// </summary>
/// <param name="client">The HTTP client.</param>
/// <param name="options">The feed settings.</param>
public sealed partial class EcbExchangeRateProvider(HttpClient client, IOptions<EcbExchangeRateOptions> options) : IExchangeRateProvider
{
    private const string BaseCurrency = "EUR";
    private const string FeedUnavailableCode = "exchange_rate_feed_unavailable";

    [GeneratedRegex("^[A-Z]{3}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CurrencyPattern { get; }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DatePattern { get; }

    /// <summary>
    /// Parses the XML of the feed.
    /// </summary>
    /// <param name="xml">The feed.</param>
    /// <returns>The quotes of the latest day.</returns>
    /// <exception cref="UpstreamFailureException">The text is not the expected XML or has no valid rate.</exception>
    public static IReadOnlyList<ExchangeRateQuote> Parse(string xml)
    {
        var days = ReadDays(xml);
        if (days.Count == 0)
        {
            throw Unavailable("ECB feed has no valid rate: the schema is not the expected eurofxref XML.");
        }

        var latest = days.Keys.Max(StringComparer.Ordinal)!;
        return days[latest];
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<ExchangeRateQuote>> GetRatesAsync(CancellationToken cancellationToken)
    {
        var body = await DownloadAsync(cancellationToken).ConfigureAwait(false);
        return Parse(body);
    }

    private static Dictionary<string, List<ExchangeRateQuote>> ReadDays(string xml)
    {
        Dictionary<string, List<ExchangeRateQuote>> days = [with(StringComparer.Ordinal)];
        XDocument document;
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            document = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            return days;
        }

        foreach (var day in document.Descendants().Where(e => e.Attribute("time") is not null))
        {
            var date = (string?)day.Attribute("time") ?? string.Empty;
            if (!DatePattern.IsMatch(date))
            {
                continue;
            }

            foreach (var cube in day.Elements())
            {
                var quote = ReadQuote(cube);
                if (quote is not null)
                {
                    _ = days.TryAdd(date, []);
                    days[date].Add(quote);
                }
            }
        }

        return days;
    }

    private static ExchangeRateQuote? ReadQuote(XElement cube)
    {
        var currency = (string?)cube.Attribute("currency") ?? string.Empty;
        var valid = decimal.TryParse((string?)cube.Attribute("rate"), NumberStyles.Number, CultureInfo.InvariantCulture, out var rate)
            && rate > 0
            && CurrencyPattern.IsMatch(currency)
            && !string.Equals(currency, BaseCurrency, StringComparison.Ordinal);
        return valid ? new ExchangeRateQuote(BaseCurrency, currency, rate) : null;
    }

    private static UpstreamFailureException Unavailable(string reason) =>
        new(FeedUnavailableCode, "Exchange-rate feed unavailable: " + reason);

    private async Task<string> DownloadAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var waits = settings.BackoffMilliseconds;
        var attempt = 0;
        while (true)
        {
            try
            {
                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                timeout.CancelAfter(TimeSpan.FromSeconds(settings.TimeoutSeconds));
                using var response = await client.GetAsync(new Uri(settings.Url), timeout.Token).ConfigureAwait(false);
                _ = response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync(timeout.Token).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
            {
                if (attempt >= waits.Count)
                {
                    throw Unavailable("the ECB feed could not be downloaded (" + exception.Message + ").");
                }

                await Task.Delay(TimeSpan.FromMilliseconds(waits[attempt]), cancellationToken).ConfigureAwait(false);
                attempt++;
            }
        }
    }
}
