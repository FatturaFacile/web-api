// <copyright file="PivotStyleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Pivot;

/// <summary>The formatting of one value.</summary>
/// <param name="Background">The background token.</param>
/// <param name="Text">The text token.</param>
public sealed record PivotStyleDto(string Background, string Text);
