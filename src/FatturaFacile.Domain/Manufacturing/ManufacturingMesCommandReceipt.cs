// <copyright file="ManufacturingMesCommandReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The receipt of an applied MES command, which makes a retry answer without applying it twice.</summary>
public sealed class ManufacturingMesCommandReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the key sent by the client.</summary>
    public string IdempotencyKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the command applied.</summary>
    public string Command { get; set; } = string.Empty;

    /// <summary>Gets or sets the phase it was applied to.</summary>
    public Guid PhaseId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
