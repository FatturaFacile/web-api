// <copyright file="SdsDeliveryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>An entry of the delivery ledger.</summary>
public sealed record SdsDeliveryDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the CustomerId value.</summary>
    public Guid CustomerId { get; init; }

    /// <summary>Gets the ProductId value.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the SdsDocumentRevisionId value.</summary>
    public Guid SdsDocumentRevisionId { get; init; }

    /// <summary>Gets the RevisionVersion value.</summary>
    public string? RevisionVersion { get; init; }

    /// <summary>Gets the TriggerType value.</summary>
    public string TriggerType { get; init; } = string.Empty;

    /// <summary>Gets the SourceDocumentType value.</summary>
    public string? SourceDocumentType { get; init; }

    /// <summary>Gets the SourceDocumentId value.</summary>
    public Guid? SourceDocumentId { get; init; }

    /// <summary>Gets the RecipientEmail value.</summary>
    public string? RecipientEmail { get; init; }

    /// <summary>Gets the RecipientPec value.</summary>
    public string? RecipientPec { get; init; }

    /// <summary>Gets the DispatchChannel value.</summary>
    public string DispatchChannel { get; init; } = string.Empty;

    /// <summary>Gets the LanguageSent value.</summary>
    public string LanguageSent { get; init; } = string.Empty;

    /// <summary>Gets the SdsSha256Snapshot value.</summary>
    public string SdsSha256Snapshot { get; init; } = string.Empty;

    /// <summary>Gets the DeliveryStatus value.</summary>
    public string DeliveryStatus { get; init; } = string.Empty;

    /// <summary>Gets the ProviderMessageId value.</summary>
    public string? ProviderMessageId { get; init; }

    /// <summary>Gets the ErrorMessage value.</summary>
    public string? ErrorMessage { get; init; }

    /// <summary>Gets the SentAt value.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets the DeliveredAt value.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets the CreatedAt value.</summary>
    public DateTime? CreatedAt { get; init; }
}
