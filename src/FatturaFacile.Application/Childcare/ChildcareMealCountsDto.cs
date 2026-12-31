// <copyright file="ChildcareMealCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The meals to prepare on a day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Meals">The number of each meal.</param>
/// <param name="DietaryRequirements">The requirements to respect.</param>
public sealed record ChildcareMealCountsDto(DateOnly Date, IReadOnlyDictionary<string, int> Meals, IReadOnlyList<ChildcareDietaryRequirementDto> DietaryRequirements);
