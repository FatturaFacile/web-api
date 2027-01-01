// <copyright file="DockWindowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A time window.</summary>
/// <param name="Start">The start.</param>
/// <param name="End">The end.</param>
public sealed record DockWindowDto(
    DateTime Start, DateTime End);
