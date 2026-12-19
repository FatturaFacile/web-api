// <copyright file="TravelProvidedMeals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The meals and the lodging the employer provides on a day of a trip.</summary>
/// <param name="Breakfast">True when the breakfast is provided.</param>
/// <param name="Lunch">True when the lunch is provided.</param>
/// <param name="Dinner">True when the dinner is provided.</param>
/// <param name="Lodging">True when the lodging is provided.</param>
public sealed record TravelProvidedMeals(bool Breakfast, bool Lunch, bool Dinner, bool Lodging)
{
    /// <summary>Gets the day on which the employer provides nothing.</summary>
    public static TravelProvidedMeals None { get; } = new(Breakfast: false, Lunch: false, Dinner: false, Lodging: false);
}
