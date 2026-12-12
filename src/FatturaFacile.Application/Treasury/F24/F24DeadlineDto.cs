// <copyright file="F24DeadlineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A deadline of the F24 calendar.</summary>
/// <param name="Key">The kind and period.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Period">The period.</param>
/// <param name="NominalDate">The statutory day.</param>
/// <param name="DueDate">The working day.</param>
/// <param name="TaxCodes">The codes.</param>
/// <param name="Label">The translated label.</param>
/// <param name="Overdue">Past and not settled.</param>
/// <param name="Delegations">The delegations of that day.</param>
public sealed record F24DeadlineDto(
    string Key,
    string Kind,
    string Period,
    DateOnly NominalDate,
    DateOnly DueDate,
    IReadOnlyList<string> TaxCodes,
    string Label,
    bool Overdue,
    IReadOnlyList<F24DeadlineDelegationDto> Delegations);
