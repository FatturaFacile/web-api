// <copyright file="GetOvertimeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Works out the overtime of an employee in a period.</summary>
/// <param name="EmployeeId">The user; the own one when it is null.</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetOvertimeQuery(Guid? EmployeeId, DateOnly? From, DateOnly? To) : IRequest<OvertimeDto>;
