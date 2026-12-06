// <copyright file="MemoryOneTimeCodeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Iam.Factors;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// <see cref="IOneTimeCodeStore"/> over <see cref="IMemoryCache"/>: six digit codes, only the SHA-256 digest is kept,
/// a code is consumed on the first match. Single node by design: register a shared store for a multi-node deployment.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryOneTimeCodeStore(IMemoryCache cache) : IOneTimeCodeStore
{
    private const string KeyPrefix = "ff:otp:";

    /// <inheritdoc/>
    public Task<string> IssueAsync(Guid userId, string purpose, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(purpose);
        var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6", CultureInfo.InvariantCulture);
        _ = cache.Set(KeyOf(userId, purpose), Digest(code), lifetime);
        return Task.FromResult(code);
    }

    /// <inheritdoc/>
    public Task<bool> ConsumeAsync(Guid userId, string purpose, string code, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(purpose);
        ArgumentNullException.ThrowIfNull(code);
        var key = KeyOf(userId, purpose);
        if (!cache.TryGetValue(key, out byte[]? expected) || expected is null)
        {
            return Task.FromResult(false);
        }

        var matches = CryptographicOperations.FixedTimeEquals(expected, Digest(code.Trim()));
        if (matches)
        {
            cache.Remove(key);
        }

        return Task.FromResult(matches);
    }

    private static string KeyOf(Guid userId, string purpose) => KeyPrefix + userId.ToString("N") + ":" + purpose;

    private static byte[] Digest(string code) => SHA256.HashData(Encoding.UTF8.GetBytes(code));
}
