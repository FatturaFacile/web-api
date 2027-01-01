// <copyright file="QualificationScoreDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The score of a criterion in an assessment.</summary>
/// <param name="CriterionId">The criterion.</param>
/// <param name="CriterionCode">Its code.</param>
/// <param name="CriterionName">Its name.</param>
/// <param name="Weight">Its weight.</param>
/// <param name="MaxScore">Its highest score.</param>
/// <param name="Score">The score.</param>
/// <param name="Notes">The notes.</param>
public sealed record QualificationScoreDto(Guid CriterionId, string? CriterionCode, string? CriterionName, string? Weight, int? MaxScore, string Score, string? Notes);
