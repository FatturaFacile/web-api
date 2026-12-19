// <copyright file="DmsApprovalTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>An approval template as returned to clients.</summary>
public sealed record DmsApprovalTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the type of document the route is meant for.</summary>
    public string? DocumentType { get; init; }

    /// <summary>Gets a value indicating whether the route can start a request.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the steps in order.</summary>
    public IReadOnlyList<DmsApprovalStepDto> Steps { get; init; } = [];
}
