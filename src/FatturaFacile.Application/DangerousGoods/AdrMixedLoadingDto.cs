// <copyright file="AdrMixedLoadingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods.Calculation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The outcome of the mixed loading check.</summary>
/// <param name="HasProhibited">Whether goods must not travel together.</param>
/// <param name="HasConditional">Whether a segregation is needed.</param>
/// <param name="Violations">The pairs.</param>
public sealed record AdrMixedLoadingDto(bool HasProhibited, bool HasConditional, IReadOnlyList<AdrViolationDto> Violations);
