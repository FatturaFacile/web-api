// <copyright file="WbsBaselineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Baselines;

/// <summary>A captured baseline.</summary>
public sealed record WbsBaselineDto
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

    /// <summary>Gets the author.</summary>
    public Guid? CapturedBy { get; init; }

    /// <summary>Gets the number of nodes.</summary>
    public int NodeCount { get; init; }

    /// <summary>Gets the frozen project figures.</summary>
    public BaselineProject? Project { get; init; }
}
