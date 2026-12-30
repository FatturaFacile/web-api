// <copyright file="AdrRequirementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>A requirement of the full ADR.</summary>
/// <param name="Code">The code.</param>
/// <param name="Text">The text.</param>
public sealed record AdrRequirementDto(string Code, string Text);
