// <copyright file="SignatureRoutingModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>How the recipients of an envelope are asked to sign.</summary>
public static class SignatureRoutingModes
{
    /// <summary>One after the other, by signing order.</summary>
    public const string Sequential = "sequential";

    /// <summary>All at the same time.</summary>
    public const string Parallel = "parallel";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sequential, Parallel];
}
