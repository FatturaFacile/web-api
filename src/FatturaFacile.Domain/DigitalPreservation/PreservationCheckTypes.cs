// <copyright file="PreservationCheckTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DigitalPreservation;

/// <summary>The kinds of periodic check of a batch.</summary>
public static class PreservationCheckTypes
{
    /// <summary>The files, the manifest and the Merkle root are checked against what was sealed.</summary>
    public const string Integrity = "integrity";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Integrity];
}
