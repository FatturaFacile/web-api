// <copyright file="ChildcareDietaryRequirementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The dietary requirements of a child expected to eat.</summary>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="Name">First and last name.</param>
/// <param name="Allergies">The allergies.</param>
/// <param name="DietaryNotes">The dietary notes.</param>
public sealed record ChildcareDietaryRequirementDto(string ReferenceCode, string Name, string? Allergies, string? DietaryNotes);
