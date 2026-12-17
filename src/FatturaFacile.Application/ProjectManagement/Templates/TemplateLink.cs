// <copyright file="TemplateLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Templates;

/// <summary>A link of a template.</summary>
public sealed record TemplateLink
{
    /// <summary>Gets the predecessor key.</summary>
    public string? Predecessor { get; init; }

    /// <summary>Gets the successor key.</summary>
    public string? Successor { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the lag.</summary>
    public int? LagDays { get; init; }
}
