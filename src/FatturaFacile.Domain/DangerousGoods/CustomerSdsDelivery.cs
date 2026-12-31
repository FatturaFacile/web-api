// <copyright file="CustomerSdsDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DangerousGoods;

/// <summary>An entry of the evidentiary ledger of the safety data sheets sent to customers (REACH art. 31).</summary>
public sealed class CustomerSdsDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the revision sent.</summary>
    public Guid SdsDocumentRevisionId { get; set; }

    /// <summary>Gets or sets the trigger.</summary>
    public string TriggerType { get; set; } = string.Empty;

    /// <summary>Gets or sets the source document type.</summary>
    public string? SourceDocumentType { get; set; }

    /// <summary>Gets or sets the source document.</summary>
    public Guid? SourceDocumentId { get; set; }

    /// <summary>Gets or sets the recipient e-mail.</summary>
    public string? RecipientEmail { get; set; }

    /// <summary>Gets or sets the recipient certified e-mail.</summary>
    public string? RecipientPec { get; set; }

    /// <summary>Gets or sets the channel, email or pec.</summary>
    public string DispatchChannel { get; set; } = "email";

    /// <summary>Gets or sets the language of the sheet sent.</summary>
    public string LanguageSent { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the sheet at the time of sending.</summary>
    public string SdsSha256Snapshot { get; set; } = string.Empty;

    /// <summary>Gets or sets the delivery status.</summary>
    public string DeliveryStatus { get; set; } = "queued";

    /// <summary>Gets or sets the message identifier of the provider.</summary>
    public string? ProviderMessageId { get; set; }

    /// <summary>Gets or sets the error of a failed delivery.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets the instant of sending.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets the instant of delivery.</summary>
    public DateTime? DeliveredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
