// <copyright file="IntrastatTransmissionChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The ways a declaration file reaches the customs service.</summary>
public static class IntrastatTransmissionChannels
{
    /// <summary>Local test channel: nothing leaves the application.</summary>
    public const string Sandbox = "sandbox";

    /// <summary>The customs telematic service configured in the deployment.</summary>
    public const string Adm = "adm";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sandbox, Adm];
}
