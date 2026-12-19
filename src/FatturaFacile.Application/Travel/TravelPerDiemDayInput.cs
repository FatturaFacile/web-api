// <copyright file="TravelPerDiemDayInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The meals and lodging the employer provides on one day, as sent by the client.</summary>
/// <param name="Day">The calendar day.</param>
/// <param name="BreakfastProvided">True when the breakfast is provided.</param>
/// <param name="LunchProvided">True when the lunch is provided.</param>
/// <param name="DinnerProvided">True when the dinner is provided.</param>
/// <param name="LodgingProvided">True when the lodging is provided.</param>
public sealed record TravelPerDiemDayInput(DateOnly? Day, bool? BreakfastProvided, bool? LunchProvided, bool? DinnerProvided, bool? LodgingProvided);
