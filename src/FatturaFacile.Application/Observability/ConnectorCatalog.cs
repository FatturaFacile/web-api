// <copyright file="ConnectorCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Observability;

/// <summary>The monitored institutional connectors.</summary>
/// <param name="options">The settings, which may replace the addresses.</param>
public sealed class ConnectorCatalog(IOptions<ObservabilityOptions> options)
{
    private static readonly int[] Redirecting = [200, 301, 302];
    private static readonly int[] Protected = [200, 301, 302, 401, 403];
    private static readonly int[] Plain = [200];

    private static readonly ConnectorDefinition[] BuiltIn =
    [
        new("sdi", "IT", "fiscal", "https://ivaservizi.agenziaentrate.gov.it/portale/", Protected),
        new("sts", "IT", "fiscal", "https://sistemats1.sanita.finanze.it/", Protected),
        new("swissdec_elm", "CH", "fiscal", "https://www.swissdec.ch/", Redirecting),
        new("zefix", "CH", "registry", "https://www.zefix.admin.ch/", Redirecting),
        new("uid_register", "CH", "registry", "https://www.uid.admin.ch/", Redirecting),
        new("vies", "EU", "registry", "https://ec.europa.eu/taxation_customs/vies/rest-api/check-status", Plain),
        new("snb", "CH", "rates", "https://data.snb.ch/", Redirecting),
        new("ecb", "EU", "rates", "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml", Plain),
        new("ebill", "CH", "payments", "https://www.six-group.com/en/products-services/banking-services/paynet.html", Redirecting),
    ];

    /// <summary>Gets every connector.</summary>
    public IReadOnlyList<ConnectorDefinition> All { get; } =
        [.. BuiltIn.Select(c => options.Value.ConnectorUrls.TryGetValue(c.Key, out var url) ? c with { Url = url } : c)];

    /// <summary>Finds a connector.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The connector, or <see langword="null"/>.</returns>
    public ConnectorDefinition? Find(string key) => All.FirstOrDefault(c => string.Equals(c.Key, key, StringComparison.Ordinal));
}
