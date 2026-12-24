// <copyright file="CustomsChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Customs;

/// <summary>
/// The ways a company talks to the customs system. "passar" and "aida" are sandbox channels: nothing reaches BAZG or ADM.
/// </summary>
public static class CustomsChannels
{
    /// <summary>The declaration never leaves the application.</summary>
    public const string Local = "local";

    /// <summary>The Swiss e-dec system.</summary>
    public const string Edec = "edec";

    /// <summary>The Swiss Passar system (sandbox).</summary>
    public const string Passar = "passar";

    /// <summary>The Italian AIDA system (sandbox).</summary>
    public const string Aida = "aida";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Local, Edec, Passar, Aida];
}
