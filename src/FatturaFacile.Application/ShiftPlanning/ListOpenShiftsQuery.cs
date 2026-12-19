// <copyright file="ListOpenShiftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the open shifts of published rosters the signed-in employee could claim: skills, certificates, leave and rest rules all pass.</summary>
/// <param name="From">The first day, or null for today.</param>
/// <param name="To">The last day, or null for 30 days after the first.</param>
public sealed record ListOpenShiftsQuery(DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<RosterAssignmentDto>>;
