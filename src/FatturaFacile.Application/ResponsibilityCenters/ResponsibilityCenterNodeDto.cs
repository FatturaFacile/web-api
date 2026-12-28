// <copyright file="ResponsibilityCenterNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A center with its children.</summary>
public sealed record ResponsibilityCenterNodeDto : ResponsibilityCenterDto
{
    /// <summary>Gets the children, by code.</summary>
    public IReadOnlyList<ResponsibilityCenterNodeDto> Children { get; init; } = [];
}
