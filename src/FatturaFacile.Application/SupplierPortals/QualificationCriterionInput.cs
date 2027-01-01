// <copyright file="QualificationCriterionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A criterion as sent; absent fields stay as they are on update.</summary>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Weight">The weight.</param>
/// <param name="MaxScore">The highest score.</param>
/// <param name="IsActive">Whether it counts.</param>
/// <param name="SortOrder">The position.</param>
public sealed record QualificationCriterionInput(string? Code, string? Name, string? Description, decimal? Weight, int? MaxScore, bool? IsActive, int? SortOrder);
