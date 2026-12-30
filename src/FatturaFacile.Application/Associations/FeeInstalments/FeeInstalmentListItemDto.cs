// <copyright file="FeeInstalmentListItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FeeInstalments;

/// <summary>An instalment with its fee.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Sequence">The position in the schedule.</param>
/// <param name="DueOn">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="PaidAmount">What was paid.</param>
/// <param name="Status">The status.</param>
/// <param name="Assignment">The fee.</param>
public sealed record FeeInstalmentListItemDto(
    Guid Id,
    int Sequence,
    DateOnly DueOn,
    decimal Amount,
    decimal PaidAmount,
    string Status,
    FeeInstalmentAssignmentDto? Assignment);
