// <copyright file="IntercompanyScopeValidationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The result of the validation of the scope of a consolidation.
/// </summary>
public sealed record IntercompanyScopeValidationDto
{
    /// <summary>Gets a value indicating whether every check passed.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets the checks.</summary>
    public IReadOnlyList<IntercompanyScopeCheckDto> Checks { get; init; } = [];
}
