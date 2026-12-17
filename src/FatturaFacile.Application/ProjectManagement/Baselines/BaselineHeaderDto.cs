// <copyright file="BaselineHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>The baseline a variance refers to.</summary>
public sealed record BaselineHeaderDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public int BaselineNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the capture time.</summary>
    public DateTime CapturedAt { get; init; }
}
