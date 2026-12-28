// <copyright file="ApiKeyIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Integrations;

/// <summary>Adds a new key, keeping only the hash of its token.</summary>
/// <param name="keys">The keys.</param>
public sealed class ApiKeyIssuer(IRepository<ApiKey> keys)
{
    /// <summary>Adds a key to the unit of work.</summary>
    /// <param name="name">The name.</param>
    /// <param name="scopes">The scopes.</param>
    /// <param name="expiresAt">The expiry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The key and its token.</returns>
    public async Task<(ApiKey Key, string Token)> IssueAsync(string name, IEnumerable<string> scopes, DateTime? expiresAt, CancellationToken cancellationToken)
    {
        var token = ApiKeyTokens.Generate();
        var key = new ApiKey
        {
            Name = name,
            Scopes = [.. scopes],
            ExpiresAt = expiresAt,
            Prefix = token[..ApiKeyTokens.DisplayLength],
            KeyHash = ApiKeyTokens.Hash(token),
        };
        await keys.AddAsync(key, cancellationToken).ConfigureAwait(false);
        return (key, token);
    }
}
