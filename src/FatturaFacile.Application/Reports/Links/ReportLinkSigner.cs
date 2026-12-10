// <copyright file="ReportLinkSigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Reports.Links;

/// <summary>
/// Signs and verifies the links of the scheduled report mails (Laravel signed URLs): the signature is an HMAC-SHA256 of the
/// path and the sorted query, so a link cannot be altered, and an optional "expires" instant limits its life.
/// </summary>
/// <param name="options">The link settings.</param>
/// <param name="clock">The clock.</param>
public sealed class ReportLinkSigner(IOptions<ReportLinkOptions> options, IDateTimeProvider clock)
{
    /// <summary>The name of the signature query parameter.</summary>
    public const string SignatureParameter = "signature";

    /// <summary>The name of the expiry query parameter (Unix seconds).</summary>
    public const string ExpiresParameter = "expires";

    private static readonly byte[] ProcessKey = RandomNumberGenerator.GetBytes(32);

    /// <summary>Signs a path.</summary>
    /// <param name="path">The path, such as "/api/v1/reports/track/open/{id}".</param>
    /// <param name="query">The query parameters, or null.</param>
    /// <param name="expiresAt">The UTC instant the link stops working, or null for a link that never expires.</param>
    /// <returns>The path with its query, "expires" and "signature".</returns>
    public string Sign(string path, IReadOnlyDictionary<string, string>? query = null, DateTime? expiresAt = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Dictionary<string, string> parameters = [with(StringComparer.Ordinal)];
        foreach (var (key, value) in query ?? new Dictionary<string, string>(StringComparer.Ordinal))
        {
            parameters[key] = value;
        }

        _ = parameters.Remove(SignatureParameter);
        if (expiresAt is { } expiry)
        {
            parameters[ExpiresParameter] = new DateTimeOffset(expiry, TimeSpan.Zero).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture);
        }

        var signature = Compute(path, parameters);
        var pairs = parameters.OrderBy(pair => pair.Key, StringComparer.Ordinal)
            .Select(pair => Uri.EscapeDataString(pair.Key) + "=" + Uri.EscapeDataString(pair.Value))
            .Append(SignatureParameter + "=" + signature);
        return path + "?" + string.Join('&', pairs);
    }

    /// <summary>Determines whether a request carries a valid, unexpired signature.</summary>
    /// <param name="path">The path of the request.</param>
    /// <param name="query">The query parameters of the request.</param>
    /// <returns><see langword="true"/> when the signature matches and the link did not expire.</returns>
    public bool IsValid(string path, IEnumerable<KeyValuePair<string, string>> query)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(query);
        var parameters = new Dictionary<string, string>(StringComparer.Ordinal);
        string? provided = null;
        foreach (var (key, value) in query)
        {
            if (string.Equals(key, SignatureParameter, StringComparison.Ordinal))
            {
                provided = value;
            }
            else
            {
                parameters[key] = value;
            }
        }

        if (provided is null)
        {
            return false;
        }

        var expected = Encoding.ASCII.GetBytes(Compute(path, parameters));
        return CryptographicOperations.FixedTimeEquals(expected, Encoding.ASCII.GetBytes(provided))
            && (!parameters.TryGetValue(ExpiresParameter, out var expires)
                || (long.TryParse(expires, NumberStyles.None, CultureInfo.InvariantCulture, out var seconds) && seconds >= new DateTimeOffset(clock.UtcNow, TimeSpan.Zero).ToUnixTimeSeconds()));
    }

    private string Compute(string path, IReadOnlyDictionary<string, string> parameters)
    {
        var canonical = path + "?" + string.Join('&', parameters.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => pair.Key + "=" + pair.Value));
        var configured = options.Value.SigningKey;
        var key = string.IsNullOrWhiteSpace(configured) ? ProcessKey : Encoding.UTF8.GetBytes(configured);
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(canonical)));
    }
}
