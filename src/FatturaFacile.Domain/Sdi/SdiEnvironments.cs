// <copyright file="SdiEnvironments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sdi;

/// <summary>
/// The environments of the SDI API providers.
/// </summary>
public static class SdiEnvironments
{
    /// <summary>Real files.</summary>
    public const string Production = "production";

    /// <summary>The test environment of the provider.</summary>
    public const string Sandbox = "sandbox";

    /// <summary>Gets every environment.</summary>
    public static IReadOnlyList<string> All { get; } = [Production, Sandbox];
}
