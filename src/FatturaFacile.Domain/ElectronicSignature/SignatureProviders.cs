// <copyright file="SignatureProviders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>The signature engines an envelope can use.</summary>
public static class SignatureProviders
{
    /// <summary>The built-in engine of the platform.</summary>
    public const string Native = "native";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Native];
}
