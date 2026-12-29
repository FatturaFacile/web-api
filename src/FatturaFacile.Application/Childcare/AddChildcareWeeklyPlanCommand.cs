// <copyright file="AddChildcareWeeklyPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Sets the weekly plan of a child from a date on.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="Days">The days.</param>
public sealed record AddChildcareWeeklyPlanCommand(Guid ChildId, DateOnly? ValidFrom, DateOnly? ValidTo, IReadOnlyDictionary<string, ChildcareWeeklyPlanDay>? Days) : IRequest<ChildcareWeeklyPlanDto>;
