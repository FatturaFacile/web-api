// <copyright file="F24LineKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The kinds of an F24 line.</summary>
public static class F24LineKinds
{
    /// <summary>A tax or contribution.</summary>
    public const string Tax = "tax";

    /// <summary>A credit compensated.</summary>
    public const string Compensation = "compensation";

    /// <summary>The legal interest of a late payment.</summary>
    public const string RavvedimentoInterest = "ravvedimento_interest";

    /// <summary>The reduced penalty of a late payment.</summary>
    public const string RavvedimentoPenalty = "ravvedimento_penalty";

    /// <summary>Gets every value, in the order of the form.</summary>
    public static IReadOnlyList<string> All { get; } = [Tax, Compensation, RavvedimentoInterest, RavvedimentoPenalty];
}
