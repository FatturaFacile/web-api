// <copyright file="ToolDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Tools;

/// <summary>
/// A draft of one of the utilities of the "Tools" section (for example a quote or a letter). It belongs to one user of one
/// company and is never an accounting document: nothing is posted, numbered fiscally or transmitted from it.
/// </summary>
public sealed class ToolDocument : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who owns the draft.</summary>
    public Guid OwnerUserId { get; set; }

    /// <summary>Gets or sets the identifier of the tool the draft belongs to.</summary>
    public string Tool { get; set; } = string.Empty;

    /// <summary>Gets or sets the title shown in the list of drafts.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the version of the payload shape, chosen by the tool.</summary>
    public int SchemaVersion { get; set; }

    /// <summary>Gets or sets the content of the draft as a JSON object.</summary>
    public string Payload { get; set; } = "{}";

    /// <inheritdoc/>
    public int LockVersion { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
