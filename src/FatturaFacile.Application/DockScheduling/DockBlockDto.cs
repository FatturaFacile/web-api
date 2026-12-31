// <copyright file="DockBlockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>A booked block of a dock.</summary>
/// <param name="Id">The id.</param>
/// <param name="Start">The start.</param>
/// <param name="End">The end.</param>
/// <param name="Status">The status.</param>
public sealed record DockBlockDto(
    Guid Id, DateTime Start, DateTime End, string Status);
