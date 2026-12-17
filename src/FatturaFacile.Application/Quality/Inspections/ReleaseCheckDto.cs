// <copyright file="ReleaseCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Whether a source document can be released.</summary>
/// <param name="Releasable">Whether nothing blocks it.</param>
/// <param name="Blocking">The blocking inspections.</param>
public sealed record ReleaseCheckDto(bool Releasable, IReadOnlyList<BlockingInspectionDto> Blocking);
