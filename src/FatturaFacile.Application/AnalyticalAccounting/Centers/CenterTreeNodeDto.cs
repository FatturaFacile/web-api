// <copyright file="CenterTreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>A center with its children, as the tree returns it.</summary>
public sealed record CenterTreeNodeDto : CenterRowDto
{
    /// <summary>Gets the child centers, by code.</summary>
    public IReadOnlyList<CenterTreeNodeDto> Children { get; init; } = [];
}
