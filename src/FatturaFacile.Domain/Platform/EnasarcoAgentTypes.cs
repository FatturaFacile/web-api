// <copyright file="EnasarcoAgentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The agent types of the Italian ENASARCO contribution (Laravel "EnasarcoParameter::AGENT_TYPES").
/// </summary>
public static class EnasarcoAgentTypes
{
    /// <summary>
    /// Gets the supported types.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = ["single_mandate", "multi_mandate"];

    /// <summary>
    /// Determines whether a type is supported (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a type of <see cref="All"/>.</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
