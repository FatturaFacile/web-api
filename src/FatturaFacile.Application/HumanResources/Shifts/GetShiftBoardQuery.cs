// <copyright file="GetShiftBoardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Reads the board of the plan: days, employees with their shifts, staffing coverage and the findings of the working time rules.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="DepartmentId">The department the board is limited to.</param>
/// <param name="Canton">The canton whose public holidays mark the days.</param>
public sealed record GetShiftBoardQuery(DateOnly? From, DateOnly? To, Guid? DepartmentId, string? Canton) : IRequest<ShiftBoardDto>;
