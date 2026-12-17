// <copyright file="OptionNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>A WBS node of a picker.</summary>
public sealed record OptionNodeDto
{
    /// <summary>Gets the node.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the WBS code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Name { get; init; } = string.Empty;
}
