// <copyright file="AuditKeyring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Derives the chain and signing keys of a tenant with HKDF-SHA256 from the master key of a version, so that the key of one tenant
/// reveals nothing about another.
/// </summary>
/// <param name="options">The settings.</param>
public sealed class AuditKeyring(IOptions<AuditLedgerOptions> options) : IAuditKeyring
{
    private const string InfoChain = "fatturafacile/audit-ledger/chain/v1";
    private const string InfoSign = "fatturafacile/audit-ledger/package/v1";
    private const string DevelopmentSecret = "fatturafacile-audit-ledger-development-only-key";
    private const int KeyLength = 32;
    private const string Base64Prefix = "base64:";

    /// <inheritdoc/>
    public int ActiveVersion => Math.Max(1, options.Value.ActiveKeyVersion);

    /// <inheritdoc/>
    public string Chain(Guid tenantId, int version, string data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Hmac(Derive(tenantId, version, InfoChain), data);
    }

    /// <inheritdoc/>
    public string Genesis(Guid tenantId, int version) => Hmac(Derive(tenantId, version, InfoChain), "audit-genesis:" + tenantId.ToString("D"));

    /// <inheritdoc/>
    public string Sign(Guid tenantId, int version, string data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return Hmac(Derive(tenantId, version, InfoSign), data);
    }

    private static string Hmac(byte[] key, string data) => Convert.ToHexStringLower(HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(data)));

    private static byte[] Decode(string secret)
    {
        if (secret.StartsWith(Base64Prefix, StringComparison.Ordinal))
        {
            Span<byte> buffer = new byte[secret.Length];
            if (Convert.TryFromBase64String(secret[Base64Prefix.Length..], buffer, out var written))
            {
                return buffer[..written].ToArray();
            }
        }

        return Encoding.UTF8.GetBytes(secret);
    }

    private byte[] Derive(Guid tenantId, int version, string info)
    {
        var master = Master(version);
        return HKDF.DeriveKey(HashAlgorithmName.SHA256, master, KeyLength, Encoding.UTF8.GetBytes(tenantId.ToString("D")), Encoding.UTF8.GetBytes(info));
    }

    private byte[] Master(int version)
    {
        var name = version.ToString(CultureInfo.InvariantCulture);
        var configured = options.Value.MasterKeys.TryGetValue(name, out var secret) && !string.IsNullOrEmpty(secret);
        return configured ? Decode(secret!) : Fallback(name);
    }

    private byte[] Fallback(string name) =>
        options.Value.AllowDevelopmentFallbackKey
            ? SHA256.HashData(Encoding.UTF8.GetBytes("audit-ledger-fallback:" + name + ":" + DevelopmentSecret))
            : throw new InvalidOperationException($"The audit ledger master key {name} is not configured (AuditLedger:MasterKeys:{name}).");
}
