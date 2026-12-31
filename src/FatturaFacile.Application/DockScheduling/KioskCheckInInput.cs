// <copyright file="KioskCheckInInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>What the driver enters at the kiosk.</summary>
public sealed record KioskCheckInInput
{
    /// <summary>Gets the qr code.</summary>
    public string? QrCode { get; init; }

    /// <summary>Gets the reference.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the plate.</summary>
    public string? Plate { get; init; }

    /// <summary>Gets the locale.</summary>
    public string? Locale { get; init; }

    /// <summary>Gets the safety rules version.</summary>
    public string? SafetyRulesVersion { get; init; }

    /// <summary>Gets the signature data.</summary>
    public string? SignatureData { get; init; }

    /// <summary>Gets the ppe.</summary>
    public IReadOnlyDictionary<string, bool>? Ppe { get; init; }

    /// <summary>Gets the kiosk id.</summary>
    public string? KioskId { get; init; }
}
