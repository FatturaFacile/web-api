// <copyright file="HmacConsentIdentifierHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Privacy.Governance;

/// <summary>
/// Hashes the consent identifiers with HMAC-SHA256 (Laravel "ConsentLedgerService::identifierHash").
/// </summary>
/// <param name="options">The privacy governance settings.</param>
public sealed class HmacConsentIdentifierHasher(IOptions<PrivacyGovernanceOptions> options) : IConsentIdentifierHasher
{
    /// <inheritdoc/>
    public string Hash(Guid tenantId, string identifier)
    {
        ArgumentNullException.ThrowIfNull(identifier);
        var configured = options.Value.IdentifierHashKey;
        var key = Encoding.UTF8.GetBytes(string.IsNullOrWhiteSpace(configured) ? tenantId.ToString("D") : configured);
        var normalized = Encoding.UTF8.GetBytes(identifier.Trim().ToLowerInvariant());
        return Convert.ToHexStringLower(HMACSHA256.HashData(key, normalized));
    }
}
