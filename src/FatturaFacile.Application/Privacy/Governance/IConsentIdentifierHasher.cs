// <copyright file="IConsentIdentifierHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Privacy.Governance;

/// <summary>
/// Hashes the identifier (e-mail) of a data subject so the consent ledger never stores it in clear.
/// </summary>
public interface IConsentIdentifierHasher
{
    /// <summary>
    /// Computes the keyed hash of an identifier: trimmed and lower-cased, then HMAC-SHA256.
    /// </summary>
    /// <param name="tenantId">The tenant the ledger belongs to.</param>
    /// <param name="identifier">The identifier.</param>
    /// <returns>The lower-case hexadecimal hash.</returns>
    public string Hash(Guid tenantId, string identifier);
}
