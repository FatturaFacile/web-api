// <copyright file="DockRefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A dock reference.</summary>
/// <param name="Id">The id.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record DockRefDto(
    Guid Id, string Code, string? Name);
