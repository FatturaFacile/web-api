// <copyright file="BlockingInspectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>An inspection that blocks a release.</summary>
/// <param name="Id">The inspection.</param>
/// <param name="Number">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Result">The result.</param>
public sealed record BlockingInspectionDto(Guid Id, string Number, string Status, string Result);
