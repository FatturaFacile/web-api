// <copyright file="AuditChainHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Computes the keyed hash of an entry of the audit ledger: the HMAC-SHA256, with the chain key of the tenant, of the canonical JSON
/// of the hashed fields followed by the hash of the previous entry.
/// </summary>
/// <param name="keyring">The keys.</param>
public sealed class AuditChainHasher(IAuditKeyring keyring)
{
    /// <summary>
    /// Gets the version of the key new entries are written with.
    /// </summary>
    public int ActiveVersion => keyring.ActiveVersion;

    /// <summary>
    /// Computes the hash of an entry.
    /// </summary>
    /// <param name="input">The hashed fields.</param>
    /// <param name="previousHash">The hash of the previous entry.</param>
    /// <returns>The hash.</returns>
    public string Hash(AuditHashInput input, string previousHash)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(previousHash);
        var fields = new JsonObject
        {
            ["tenant_id"] = input.TenantId.ToString("D"),
            ["company_id"] = input.CompanyId.ToString("D"),
            ["sequence"] = input.Sequence,
            ["occurred_at"] = AuditCanonicalJson.Timestamp(input.EventTimestamp),
            ["category"] = input.Category,
            ["module_code"] = input.ModuleCode,
            ["action"] = input.Action,
            ["resource_type"] = input.ResourceType,
            ["resource_id"] = input.ResourceId,
            ["actor_type"] = input.ActorType,
            ["actor_ref"] = input.ActorRef,
            ["impersonator_ref"] = input.ImpersonatorRef,
            ["changes"] = AuditCanonicalJson.Parse(input.ChangesJson),
            ["context"] = AuditCanonicalJson.Parse(input.ContextJson),
            ["key_version"] = input.KeyVersion,
        };
        return keyring.Chain(input.TenantId, input.KeyVersion, AuditCanonicalJson.Serialize(fields) + previousHash);
    }

    /// <summary>
    /// Gets the hash that starts the chain of a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="keyVersion">The key version of the first entry.</param>
    /// <returns>The genesis hash.</returns>
    public string Genesis(Guid tenantId, int keyVersion) => keyring.Genesis(tenantId, keyVersion);
}
