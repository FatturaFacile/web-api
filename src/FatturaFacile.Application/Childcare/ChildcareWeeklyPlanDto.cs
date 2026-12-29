// <copyright file="ChildcareWeeklyPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A weekly plan.</summary>
/// <param name="Id">The plan.</param>
/// <param name="ChildId">The child.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="Days">The days.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareWeeklyPlanDto(Guid Id, Guid ChildId, DateOnly ValidFrom, DateOnly? ValidTo, IReadOnlyDictionary<string, ChildcareWeeklyPlanDay> Days, DateTime? CreatedAt, DateTime? UpdatedAt);
