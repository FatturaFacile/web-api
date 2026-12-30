// <copyright file="EnasarcoMandates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>Enasarco mandates of an agent.</summary>
public static class EnasarcoMandates
{
    /// <summary>Single-firm agent.</summary>
    public const string Mono = "mono";

    /// <summary>Multi-firm agent.</summary>
    public const string Pluri = "pluri";

    /// <summary>Gets all mandates.</summary>
    public static IReadOnlyList<string> All { get; } = [Mono, Pluri];
}
