// <copyright file="OptionProjectDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>An open project.</summary>
public sealed record OptionProjectDto
{
    /// <summary>Gets the project.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ProjectNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the customer.</summary>
    public string? ClientName { get; init; }

    /// <summary>Gets a value indicating whether new rows are billable.</summary>
    public bool IsBillableDefault { get; init; }

    /// <summary>Gets the WBS nodes.</summary>
    public IReadOnlyList<OptionNodeDto> WbsNodes { get; init; } = [];
}
