// <copyright file="ProjectTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>A project template.</summary>
public sealed record ProjectTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets a value indicating whether it can be used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the number of nodes.</summary>
    public int NodeCount { get; init; }

    /// <summary>Gets the number of links.</summary>
    public int DependencyCount { get; init; }
}
