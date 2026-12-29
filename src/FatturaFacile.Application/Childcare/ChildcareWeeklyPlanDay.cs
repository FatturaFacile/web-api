// <copyright file="ChildcareWeeklyPlanDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The planned attendance on a weekday.</summary>
/// <param name="From">Arrival, HH:mm.</param>
/// <param name="To">Departure, HH:mm.</param>
/// <param name="Meals">The meals.</param>
public sealed record ChildcareWeeklyPlanDay(string? From, string? To, IReadOnlyList<string>? Meals);
