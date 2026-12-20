// <copyright file="PreservationJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The regimes a batch is preserved under.</summary>
public static class PreservationJurisdictions
{
    /// <summary>Italian digital preservation (CAD, DMS 3 April 2013).</summary>
    public const string Italy = "it";

    /// <summary>Swiss retention of business records (GeBueV, SR 221.431).</summary>
    public const string Switzerland = "ch";

    /// <summary>Gets every regime.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];
}
