// <copyright file="CampaignDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A campaign.</summary>
public sealed class CampaignDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the purpose.</summary>
    public string Purpose { get; init; } = string.Empty;

    /// <summary>Gets where the audience comes from: "segment" or "list".</summary>
    public string AudienceSource { get; init; } = string.Empty;

    /// <summary>Gets the segment.</summary>
    public Guid? SegmentId { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the text.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it is due.</summary>
    public DateTime? ScheduledAt { get; init; }

    /// <summary>Gets when sending started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when sending ended.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the number of recipients.</summary>
    public int RecipientsCount { get; init; }

    /// <summary>Gets the number sent.</summary>
    public int SentCount { get; init; }

    /// <summary>Gets the number failed.</summary>
    public int FailedCount { get; init; }

    /// <summary>Gets the number suppressed.</summary>
    public int SuppressedCount { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
