// <copyright file="ScadenzarioSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Scadenzario;

/// <summary>The sources of the scadenzario.</summary>
public static class ScadenzarioSources
{
    /// <summary>The customer receivables.</summary>
    public const string Receivables = "receivables";

    /// <summary>The supplier payables.</summary>
    public const string Payables = "payables";

    /// <summary>The F24 deadlines.</summary>
    public const string F24 = "f24";

    /// <summary>Gets every source.</summary>
    public static IReadOnlyList<string> All { get; } = [Receivables, Payables, F24];
}
