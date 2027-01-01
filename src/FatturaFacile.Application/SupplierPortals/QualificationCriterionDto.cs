// <copyright file="QualificationCriterionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A criterion of the qualification checklist.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Weight">The relative weight, two decimals.</param>
/// <param name="MaxScore">The highest score.</param>
/// <param name="IsActive">Whether it counts.</param>
/// <param name="SortOrder">The position.</param>
public sealed record QualificationCriterionDto(Guid Id, string Code, string Name, string? Description, string Weight, int MaxScore, bool IsActive, int SortOrder);
