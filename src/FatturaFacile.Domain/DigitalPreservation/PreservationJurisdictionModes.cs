// <copyright file="PreservationJurisdictionModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The regimes a company configures its digital preservation for.</summary>
public static class PreservationJurisdictionModes
{
    /// <summary>Italian digital preservation only.</summary>
    public const string Italy = PreservationJurisdictions.Italy;

    /// <summary>Swiss retention only.</summary>
    public const string Switzerland = PreservationJurisdictions.Switzerland;

    /// <summary>Both regimes.</summary>
    public const string Both = "both";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland, Both];
}
