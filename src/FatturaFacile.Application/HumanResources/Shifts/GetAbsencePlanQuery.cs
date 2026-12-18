// <copyright file="GetAbsencePlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Reads who is away and why, day by day: approved leave and published absence shifts.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="DepartmentId">The department the plan is limited to.</param>
public sealed record GetAbsencePlanQuery(DateOnly? From, DateOnly? To, Guid? DepartmentId) : IRequest<IReadOnlyList<AbsencePlanEntryDto>>;
