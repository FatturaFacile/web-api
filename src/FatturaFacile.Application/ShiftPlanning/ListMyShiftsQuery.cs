// <copyright file="ListMyShiftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Lists the published shifts of the signed-in employee in a date window (default: the next 30 days), with the tags of the supplements.</summary>
/// <param name="From">The first day, or null for today.</param>
/// <param name="To">The last day, or null for 30 days after the first.</param>
public sealed record ListMyShiftsQuery(DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<RosterAssignmentDto>>;
