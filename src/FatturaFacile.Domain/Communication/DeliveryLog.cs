// <copyright file="DeliveryLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>One delivery attempt; the text of the message is never stored (table "delivery_logs").</summary>
public sealed class DeliveryLog : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the driver.</summary>
    public string Driver { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of the sent document.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the sent document.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>Gets or sets the recipient.</summary>
    public string Recipient { get; set; } = string.Empty;

    /// <summary>Gets or sets the outcome.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference of the provider.</summary>
    public string? ProviderReference { get; set; }

    /// <summary>Gets or sets why it failed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the sender.</summary>
    public Guid? SentBy { get; set; }

    /// <summary>Gets or sets the kind of message.</summary>
    public string MessageType { get; set; } = DeliveryMessageTypes.Message;

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the template code.</summary>
    public string? TemplateCode { get; set; }

    /// <summary>Gets or sets the language of the template.</summary>
    public string? Locale { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
