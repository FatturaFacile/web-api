// <copyright file="FivePerMilleExpenseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>An expense paid with an allocation.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="AllocationId">The allocation.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
public sealed record FivePerMilleExpenseDto(
    Guid Id,
    Guid AllocationId,
    Guid CategoryId,
    DateOnly IncurredOn,
    string Description,
    decimal Amount);
