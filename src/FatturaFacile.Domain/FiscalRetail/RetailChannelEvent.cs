// <copyright file="RetailChannelEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FiscalRetail;

/// <summary>An event of the sales channels, read by the web shops and the tills with a cursor.</summary>
public sealed class RetailChannelEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the position in the feed of the company, without gaps: the cursor.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the channel that caused it.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the data as JSON.</summary>
    public string PayloadJson { get; set; } = "{}";

    /// <summary>Gets or sets when it happened (UTC).</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
