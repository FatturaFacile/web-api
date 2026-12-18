// <copyright file="AttTerminalSwipe.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Attendance;

/// <summary>One swipe of a badge at a kiosk or a hardware terminal.</summary>
public sealed record AttTerminalSwipe
{
    /// <summary>Gets the position of the swipe in the request, for the error messages.</summary>
    public int Index { get; init; }

    /// <summary>Gets the identifier the device gives the swipe; a retry with the same one is recognised.</summary>
    public Optional<string?> ExternalId { get; init; }

    /// <summary>Gets the badge, QR or NFC payload.</summary>
    public Optional<string?> BadgeIdentifier { get; init; }

    /// <summary>Gets the punch the employee chose; the next one of the shift when missing.</summary>
    public Optional<string?> EventType { get; init; }

    /// <summary>Gets the instant of the swipe; the server time when missing.</summary>
    public Optional<string?> OccurredAt { get; init; }

    /// <summary>Gets the work mode; on site when missing.</summary>
    public Optional<string?> WorkMode { get; init; }
}
