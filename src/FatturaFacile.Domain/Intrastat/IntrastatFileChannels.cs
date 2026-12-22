// <copyright file="IntrastatFileChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The kinds of file the customs agency takes.</summary>
public static class IntrastatFileChannels
{
    /// <summary>The file is sent through the Entratel service.</summary>
    public const string Entratel = "entratel";

    /// <summary>The file is delivered to a customs office, which needs a user code and a site progressive.</summary>
    public const string Customs = "customs";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Entratel, Customs];
}
