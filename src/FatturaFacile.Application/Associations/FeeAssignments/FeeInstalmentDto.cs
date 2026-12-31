// <copyright file="FeeInstalmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeAssignments;

/// <summary>One instalment of a fee.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sequence">The position.</param>
/// <param name="DueOn">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaidAmount">The amount paid.</param>
/// <param name="Status">open, partial, paid or cancelled.</param>
public sealed record FeeInstalmentDto(
    Guid Id,
    int Sequence,
    DateOnly DueOn,
    decimal Amount,
    decimal PaidAmount,
    string Status);
