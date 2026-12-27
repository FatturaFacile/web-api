// <copyright file="CampaignRecipientDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A line of the send log.</summary>
public sealed class CampaignRecipientDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the lead.</summary>
    public Guid? LeadId { get; init; }

    /// <summary>Gets the address.</summary>
    public string? Address { get; init; }

    /// <summary>Gets the outcome.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets why nothing was sent.</summary>
    public string? SuppressionReason { get; init; }

    /// <summary>Gets the delivery attempt.</summary>
    public Guid? DeliveryLogId { get; init; }

    /// <summary>Gets why it failed.</summary>
    public string? Error { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public DateTime? SentAt { get; init; }
}
