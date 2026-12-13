// <copyright file="SedaMessageTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The kinds of SEDA message.</summary>
public static class SedaMessageTypes
{
    /// <summary>Mandate activation (pain.009).</summary>
    public const string Activation = "activation";

    /// <summary>Mandate amendment (pain.010).</summary>
    public const string Modification = "modification";

    /// <summary>Mandate cancellation (pain.011).</summary>
    public const string Cancellation = "cancellation";

    /// <summary>Answer of the debtor bank (pain.012).</summary>
    public const string Response = "response";

    /// <summary>Gets the types that can be requested.</summary>
    public static IReadOnlyList<string> Requests { get; } = [Activation, Modification, Cancellation];
}
