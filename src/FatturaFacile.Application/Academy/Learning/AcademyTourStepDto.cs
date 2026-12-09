// <copyright file="AcademyTourStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Learning;

/// <summary>
/// A tour step in the language of the answer.
/// </summary>
/// <param name="Route">The screen.</param>
/// <param name="Selector">The element to highlight.</param>
/// <param name="Placement">The placement.</param>
/// <param name="Text">The instruction.</param>
public sealed record AcademyTourStepDto(string Route, string Selector, string Placement, string Text);
