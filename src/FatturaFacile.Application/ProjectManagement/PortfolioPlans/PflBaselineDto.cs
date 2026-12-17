// <copyright file="PflBaselineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A baseline with its snapshot.</summary>
public sealed record PflBaselineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the number.</summary>
    public int BaselineNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the capture time.</summary>
    public DateTime CapturedAt { get; init; }

    /// <summary>Gets who captured it.</summary>
    public Guid? CapturedBy { get; init; }

    /// <summary>Gets the snapshot.</summary>
    public JsonElement SnapshotJson { get; init; }
}
