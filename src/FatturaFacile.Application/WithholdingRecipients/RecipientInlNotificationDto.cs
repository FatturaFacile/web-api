// <copyright file="RecipientInlNotificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A preventive INL communication.</summary>
public sealed record RecipientInlNotificationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientProfileId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the first day of work.</summary>
    public DateOnly WorkStartDate { get; init; }

    /// <summary>Gets the last day of work.</summary>
    public DateOnly WorkEndDate { get; init; }

    /// <summary>Gets the activity.</summary>
    public string ActivityDescription { get; init; } = string.Empty;

    /// <summary>Gets the place of work.</summary>
    public string? WorkPlace { get; init; }

    /// <summary>Gets the estimated compensation.</summary>
    public decimal EstimatedCompensation { get; init; }

    /// <summary>Gets the moment it was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets a value indicating whether it was sent in time.</summary>
    public bool SentBeforeStart { get; init; }

    /// <summary>Gets the protocol reference.</summary>
    public string? ProtocolReference { get; init; }

    /// <summary>Gets the structured content.</summary>
    public JsonElement? Payload { get; init; }
}
