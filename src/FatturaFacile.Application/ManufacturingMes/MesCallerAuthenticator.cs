// <copyright file="MesCallerAuthenticator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>
/// Authenticates the MES Core: "X-Mes-Signature: t=&lt;unix&gt;,kid=&lt;key&gt;,v1=&lt;hex&gt;" with v1 = HMAC-SHA256(secret, t + "." + body).
/// A key only reaches the companies it lists.
/// </summary>
/// <param name="options">The keys.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The active company.</param>
public sealed class MesCallerAuthenticator(IOptions<MesIntegrationOptions> options, IDateTimeProvider clock, ITenantProvider tenants)
{
    /// <summary>Computes the signature of a body.</summary>
    /// <param name="secret">The secret.</param>
    /// <param name="timestamp">The unix time.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>The lowercase hexadecimal signature.</returns>
    public static string Sign(string secret, long timestamp, string body)
    {
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(body);
        var message = string.Create(CultureInfo.InvariantCulture, $"{timestamp}.{body}");
        return Convert.ToHexStringLower(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(message)));
    }

    /// <summary>Verifies the caller and enters the company of the request.</summary>
    /// <param name="credentials">The credentials.</param>
    /// <returns>The company.</returns>
    /// <exception cref="UnauthenticatedException">The signature is not valid.</exception>
    /// <exception cref="BadRequestException">The company header is missing.</exception>
    /// <exception cref="ForbiddenAccessException">The key may not address the company.</exception>
    public Guid Authenticate(MesCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        var fields = (credentials.Signature ?? string.Empty)
            .Split(',', StringSplitOptions.TrimEntries)
            .Select(part => part.Split('=', 2))
            .Where(pair => pair.Length == 2)
            .GroupBy(pair => pair[0], StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Last()[1], StringComparer.Ordinal);
        var signature = fields.GetValueOrDefault("v1");
        var hasTimestamp = long.TryParse(fields.GetValueOrDefault("t"), NumberStyles.None, CultureInfo.InvariantCulture, out var timestamp);
        var key = options.Value.Keys.TryGetValue(fields.GetValueOrDefault("kid") ?? string.Empty, out var found) ? found : null;
        if (!hasTimestamp || signature is null || string.IsNullOrEmpty(key?.Secret))
        {
            throw Invalid("The signature is missing, malformed or made with an unknown key.");
        }

        var now = new DateTimeOffset(clock.UtcNow, TimeSpan.Zero).ToUnixTimeSeconds();
        if (Math.Abs((decimal)now - timestamp) > options.Value.SignatureToleranceSeconds)
        {
            throw Invalid("The signature timestamp is outside the accepted window.");
        }

        var expected = Encoding.UTF8.GetBytes(Sign(key.Secret, timestamp, credentials.Body));
        if (!CryptographicOperations.FixedTimeEquals(expected, Encoding.UTF8.GetBytes(signature.ToLowerInvariant())))
        {
            throw Invalid("The signature does not match the request.");
        }

        if (!Guid.TryParse(credentials.TenantId, out var tenantId))
        {
            throw new BadRequestException("mfg_mes_tenant_missing", "The X-Tenant-Id header must carry the tenant id.");
        }

        if (!key.Tenants.Contains(tenantId))
        {
            throw new ForbiddenAccessException("mfg_mes_tenant_forbidden", "The signing key may not address this tenant.");
        }

        tenants.SetTenant(tenantId);
        return tenantId;
    }

    private static UnauthenticatedException Invalid(string message) => new("mfg_mes_signature", message);
}
