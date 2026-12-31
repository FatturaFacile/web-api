// <copyright file="DockDisplayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The yard display.</summary>
/// <param name="UpdatedAt">The updated at.</param>
/// <param name="Calls">The calls.</param>
public sealed record DockDisplayDto(
    DateTime UpdatedAt, IReadOnlyList<DockDisplayCallDto> Calls);
