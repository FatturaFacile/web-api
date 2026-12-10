// <copyright file="AuditResourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The record types whose history can be read, with the module a member needs to read it (the Laravel "history_resources"
/// configuration). The history of a type that is not listed is refused.
/// </summary>
public static class AuditResourceTypes
{
    private static readonly Dictionary<string, string> Modules = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Invoice"] = "invoicing",
        ["Contact"] = "crm",
        ["Payment"] = "invoicing",
        ["User"] = "system",
    };

    /// <summary>
    /// Gets the module a member needs to read the history of a record type.
    /// </summary>
    /// <param name="resourceType">The record type.</param>
    /// <returns>The module key, or <see langword="null"/> when the history of the type is not exposed.</returns>
    public static string? Module(string? resourceType) =>
        resourceType is not null && Modules.TryGetValue(resourceType.Trim(), out var module) ? module : null;

    /// <summary>
    /// Gets the names a record type is stored under in the ledger.
    /// </summary>
    /// <param name="resourceType">The record type.</param>
    /// <returns>The candidate names: the type as given and, for a known type, its canonical spelling.</returns>
    public static IReadOnlyList<string> Candidates(string resourceType)
    {
        ArgumentNullException.ThrowIfNull(resourceType);
        var given = resourceType.Trim();
        var canonical = Modules.Keys.FirstOrDefault(k => string.Equals(k, given, StringComparison.OrdinalIgnoreCase));
        return canonical is null || string.Equals(canonical, given, StringComparison.Ordinal) ? [given] : [given, canonical];
    }
}
