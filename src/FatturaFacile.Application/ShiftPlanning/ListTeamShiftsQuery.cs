// <copyright file="ListTeamShiftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the published shifts of the colleagues who share a roster with the signed-in employee: name, template and time only, no cost.</summary>
/// <param name="From">The first day, or null for today.</param>
/// <param name="To">The last day, or null for 30 days after the first.</param>
public sealed record ListTeamShiftsQuery(DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<RosterTeamShiftDto>>;
