// <copyright file="SalaryDeclarationVersions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The versions of the layout of the salary declaration.</summary>
public static class SalaryDeclarationVersions
{
    /// <summary>The version used when a request gives none.</summary>
    public const string Default = "6.0";

    /// <summary>Gets the versions a request can name.</summary>
    public static IReadOnlyList<string> Supported { get; } = ["5.0", "6.0"];

    /// <summary>Checks a requested version, none is fine.</summary>
    /// <param name="version">The version.</param>
    /// <returns>True when the version is none or supported.</returns>
    public static bool IsValid(string? version) => version is null || Supported.Contains(version, StringComparer.Ordinal);
}
