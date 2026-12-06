// <copyright file="EcbExchangeRateOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Settings;

/// <summary>
/// Settings of the European Central Bank rate feed, section "ExchangeRates:Ecb".
/// </summary>
public sealed class EcbExchangeRateOptions
{
    /// <summary>
    /// The name of the configuration section.
    /// </summary>
    public const string SectionName = "ExchangeRates:Ecb";

    /// <summary>
    /// Gets or sets the address of the daily reference rates (eurofxref XML).
    /// </summary>
    public string Url { get; set; } = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";

    /// <summary>
    /// Gets or sets the timeout of one request, in seconds.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 5;

    /// <summary>
    /// Gets the waits between the attempts, in milliseconds; the feed is tried once more after each wait.
    /// </summary>
    public IList<int> BackoffMilliseconds { get; } = [300, 900, 2700];
}
