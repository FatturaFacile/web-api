// <copyright file="RecipientCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The annual declaration of an agent.</summary>
public sealed record RecipientCertificateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the recipient.</summary>
    public Guid RecipientProfileId { get; init; }

    /// <summary>Gets the year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the day of receipt.</summary>
    public DateOnly ReceivedOn { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly ValidTo { get; init; }

    /// <summary>Gets the PEC message identifier.</summary>
    public string? PecMessageId { get; init; }

    /// <summary>Gets the PEC archive reference.</summary>
    public string? PecArchiveReference { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets "expired", "upcoming", "expiring" or "active".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it arrived before its validity.</summary>
    public bool ReceivedInTime { get; init; }
}
