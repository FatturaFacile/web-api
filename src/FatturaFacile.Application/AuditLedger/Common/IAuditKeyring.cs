// <copyright file="IAuditKeyring.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The keys of the audit ledger, derived per tenant from the master key of a version.
/// </summary>
public interface IAuditKeyring
{
    /// <summary>
    /// Gets the version of the key new entries are written with.
    /// </summary>
    public int ActiveVersion { get; }

    /// <summary>
    /// Computes the keyed hash (HMAC-SHA256, hexadecimal) of a text with the chain key of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="version">The key version.</param>
    /// <param name="data">The text.</param>
    /// <returns>The hash.</returns>
    public string Chain(Guid tenantId, int version, string data);

    /// <summary>
    /// Gets the hash that starts the chain of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="version">The key version.</param>
    /// <returns>The genesis hash.</returns>
    public string Genesis(Guid tenantId, int version);

    /// <summary>
    /// Signs a text (a checkpoint or an export package) with the signing key of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="version">The key version.</param>
    /// <param name="data">The text.</param>
    /// <returns>The signature (hexadecimal).</returns>
    public string Sign(Guid tenantId, int version, string data);
}
