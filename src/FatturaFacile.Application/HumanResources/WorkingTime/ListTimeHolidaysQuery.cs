// <copyright file="ListTimeHolidaysQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Lists the public holidays of a canton and year.</summary>
/// <param name="Canton">The canton, or null for the canton of the time profile of the current user.</param>
/// <param name="Year">The year, or null for the current one.</param>
public sealed record ListTimeHolidaysQuery(string? Canton, int? Year) : IRequest<IReadOnlyList<TimeHolidayDto>>;
