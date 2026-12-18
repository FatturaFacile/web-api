// <copyright file="GetMyShiftsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Lists the published shifts of the signed-in user in a period.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetMyShiftsQuery(DateOnly? From, DateOnly? To) : IRequest<IReadOnlyList<ShiftCellDto>>;
