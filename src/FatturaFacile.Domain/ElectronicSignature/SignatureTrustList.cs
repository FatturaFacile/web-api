// <copyright file="SignatureTrustList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>What the last synchronisation of a trusted list did: when, with which outcome and how many anchors it left.</summary>
public sealed class SignatureTrustList : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The synchronisation worked.</summary>
    public const string Ok = "ok";

    /// <summary>The synchronisation failed; the anchors of the previous one are kept.</summary>
    public const string Failed = "failed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the list, see <see cref="SignatureTrustSources"/>.</summary>
    public string Source { get; set; } = SignatureTrustSources.Eu;

    /// <summary>Gets or sets when the list was last synchronised, with or without success.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>Gets or sets the outcome of the last synchronisation: ok or failed.</summary>
    public string? LastStatus { get; set; }

    /// <summary>Gets or sets the message of the last synchronisation.</summary>
    public string? LastMessage { get; set; }

    /// <summary>Gets or sets the number of anchors the list holds.</summary>
    public int AnchorCount { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
