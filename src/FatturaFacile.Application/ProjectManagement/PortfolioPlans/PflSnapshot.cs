// <copyright file="PflSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The content of a baseline.</summary>
/// <param name="Project">The project.</param>
/// <param name="Nodes">The nodes.</param>
public sealed record PflSnapshot(PflSnapshotProject Project, IReadOnlyList<PflSnapshotNode> Nodes)
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads a stored snapshot.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The snapshot.</returns>
    public static PflSnapshot Parse(string json) => JsonSerializer.Deserialize<PflSnapshot>(json, Options)!;

    /// <summary>Writes the snapshot.</summary>
    /// <returns>The JSON.</returns>
    public string ToJson() => JsonSerializer.Serialize(this, Options);
}
