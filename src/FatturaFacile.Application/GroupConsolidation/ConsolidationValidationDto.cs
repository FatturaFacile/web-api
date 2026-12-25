// <copyright file="ConsolidationValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The pre-run checks of a perimeter.</summary>
public sealed record ConsolidationValidationDto
{
    /// <summary>Gets a value indicating whether the perimeter can be consolidated.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets the checks.</summary>
    public IReadOnlyList<ConsolidationCheckDto> Checks { get; init; } = [];
}
