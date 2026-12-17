// <copyright file="ManufacturingMesInboxEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An MES event already processed, so that a redelivery is answered as a duplicate.</summary>
public sealed class ManufacturingMesInboxEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the identifier of the event.</summary>
    public Guid EventId { get; set; }

    /// <summary>Gets or sets the type of the event.</summary>
    public string EventType { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
