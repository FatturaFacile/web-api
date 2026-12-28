// <copyright file="ContactPreferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>One channel of a contact.</summary>
public sealed class ContactPreferenceDto
{
    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the contact opted out.</summary>
    public bool IsOptedOut { get; init; }

    /// <summary>Gets why.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets when it changed.</summary>
    public DateTime? ChangedAt { get; init; }

    /// <summary>Gets the effective marketing consent: granted, withdrawn or null.</summary>
    public string? MarketingConsent { get; init; }

    /// <summary>Gets a value indicating whether marketing may be sent.</summary>
    public bool CanReceiveMarketing { get; init; }
}
