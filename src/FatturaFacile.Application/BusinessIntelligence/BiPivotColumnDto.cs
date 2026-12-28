// <copyright file="BiPivotColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A column of a pivot table.</summary>
/// <param name="Members">The members of the column dimensions.</param>
public sealed record BiPivotColumnDto(IReadOnlyList<string?> Members);
