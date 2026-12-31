// <copyright file="RetailSyncConflict.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>An offline sale the server could not take in, kept for a manager to settle.</summary>
public sealed class RetailSyncConflict : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the key the till gave the sale.</summary>
    public Guid ClientUuid { get; set; }

    /// <summary>Gets or sets the till that sent the sale.</summary>
    public Guid? PosTerminalId { get; set; }

    /// <summary>Gets or sets the reason code.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the explanation.</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Gets or sets the sale as the till sent it, in JSON.</summary>
    public string PayloadJson { get; set; } = "{}";

    /// <summary>Gets or sets how the conflict was settled.</summary>
    public string? Resolution { get; set; }

    /// <summary>Gets or sets when the conflict was settled.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets who settled the conflict.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
