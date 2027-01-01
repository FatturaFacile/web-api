// <copyright file="DockPassDockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The dock of an access pass.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record DockPassDockDto(
    string Code, string? Name);
