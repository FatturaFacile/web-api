// <copyright file="SignatureTrustSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The trusted lists the validator takes its trust anchors from.</summary>
public static class SignatureTrustSources
{
    /// <summary>The longest source name.</summary>
    public const int MaxLength = 8;

    /// <summary>The European Union list of trusted lists (eIDAS).</summary>
    public const string Eu = "eu";

    /// <summary>The Swiss trusted list (ZertES).</summary>
    public const string Ch = "ch";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Eu, Ch];
}
