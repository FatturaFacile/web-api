// <copyright file="MetricsScrapeAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Observability;

namespace FatturaFacile.Api.Observability;

/// <summary>
/// Who may read "/metrics": the bearer token (or "X-Metrics-Token") of "Observability:MetricsToken", or an address of
/// "Observability:MetricsAllowedIps". With neither configured the endpoint does not exist.
/// </summary>
public static class MetricsScrapeAccess
{
    private const string Bearer = "Bearer ";

    /// <summary>Decides the answer to a scrape.</summary>
    /// <param name="options">The settings.</param>
    /// <param name="request">The request.</param>
    /// <returns>200, 403 or 404.</returns>
    public static int Check(ObservabilityOptions options, HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(request);
        var token = options.MetricsToken;
        var allowed = options.MetricsAllowedIps;
        if (!options.MetricsEnabled || (string.IsNullOrEmpty(token) && allowed.Count == 0))
        {
            return StatusCodes.Status404NotFound;
        }

        if (!string.IsNullOrEmpty(token))
        {
            var authorization = request.Headers.Authorization.ToString();
            var given = authorization.StartsWith(Bearer, StringComparison.OrdinalIgnoreCase)
                ? authorization[Bearer.Length..].Trim()
                : request.Headers["X-Metrics-Token"].ToString();
            if (given.Length > 0 && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(token), Encoding.UTF8.GetBytes(given)))
            {
                return StatusCodes.Status200OK;
            }
        }

        return IsAllowed(allowed, request.HttpContext.Connection.RemoteIpAddress) ? StatusCodes.Status200OK : StatusCodes.Status403Forbidden;
    }

    /// <summary>Determines whether an address is one of the allowed addresses or ranges.</summary>
    /// <param name="allowed">Addresses and CIDR ranges.</param>
    /// <param name="address">The caller.</param>
    /// <returns><see langword="true"/> when allowed.</returns>
    public static bool IsAllowed(IEnumerable<string> allowed, IPAddress? address)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        if (address is null)
        {
            return false;
        }

        var caller = address.IsIPv4MappedToIPv6 ? address.MapToIPv4() : address;
        return allowed.Any(entry => entry.Contains('/', StringComparison.Ordinal)
            ? IPNetwork.TryParse(entry, out var network) && network.Contains(caller)
            : IPAddress.TryParse(entry, out var single) && single.Equals(caller));
    }
}
