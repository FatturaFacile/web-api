// <copyright file="RecordFivePerMilleExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Records an expense paid with an allocation.</summary>
/// <param name="AllocationId">The allocation.</param>
/// <param name="CategoryId">The category.</param>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
public sealed record RecordFivePerMilleExpenseCommand(
    Guid AllocationId,
    Guid? CategoryId,
    DateOnly? IncurredOn,
    string? Description,
    decimal? Amount) : IRequest<FivePerMilleExpenseDto>;
