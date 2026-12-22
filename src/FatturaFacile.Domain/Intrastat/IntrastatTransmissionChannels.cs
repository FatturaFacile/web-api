// <copyright file="IntrastatTransmissionChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The ways a declaration file reaches the customs agency.</summary>
public static class IntrastatTransmissionChannels
{
    /// <summary>The file is built and the user sends it to the customs agency.</summary>
    public const string Manual = "manual";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Manual];
}
