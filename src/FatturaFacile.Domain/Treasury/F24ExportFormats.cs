// <copyright file="F24ExportFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The formats of the telematic file.</summary>
public static class F24ExportFormats
{
    /// <summary>The bank flow.</summary>
    public const string Cbi = "cbi";

    /// <summary>The Agenzia delle Entrate flow.</summary>
    public const string Entratel = "entratel";

    /// <summary>Gets every value, in the order of the form.</summary>
    public static IReadOnlyList<string> All { get; } = [Cbi, Entratel];
}
