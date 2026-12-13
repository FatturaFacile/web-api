// <copyright file="SedaMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A SEDA mandate alignment message ("seda_messages").</summary>
public sealed class SedaMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the mandate.</summary>
    public Guid MandateId { get; set; }

    /// <summary>Gets or sets outbound or inbound.</summary>
    public string Direction { get; set; } = SedaDirections.Outbound;

    /// <summary>Gets or sets the kind of message.</summary>
    public string MessageType { get; set; } = SedaMessageTypes.Activation;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SedaMessageStatuses.Pending;

    /// <summary>Gets or sets the reference shared by a request and its answer.</summary>
    public string Reference { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason code of the answer.</summary>
    public string? ResponseCode { get; set; }

    /// <summary>Gets or sets the XML.</summary>
    public string? Payload { get; set; }

    /// <summary>Gets or sets when the answer was recorded.</summary>
    public DateTime? ProcessedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
