// <copyright file="GetDailyCheckQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Gets the opening check of a day.
/// </summary>
/// <param name="Date">The day as "yyyy-MM-dd", today when empty.</param>
public sealed record GetDailyCheckQuery(string? Date) : IRequest<DailyCheckDto?>;
