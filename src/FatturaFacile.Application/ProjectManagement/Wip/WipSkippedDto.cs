// <copyright file="WipSkippedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>A project a batch could not value.</summary>
public sealed record WipSkippedDto
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the reason.</summary>
    public string Reason { get; init; } = string.Empty;
}
