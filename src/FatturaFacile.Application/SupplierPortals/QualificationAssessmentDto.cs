// <copyright file="QualificationAssessmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A qualification assessment with its scores.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="OnboardingId">The onboarding.</param>
/// <param name="Status">draft or completed.</param>
/// <param name="TotalScore">The weighted score.</param>
/// <param name="Band">A, B or C.</param>
/// <param name="Outcome">The outcome.</param>
/// <param name="AssessedBy">The assessor.</param>
/// <param name="CompletedAt">Completion time.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Scores">The scores.</param>
/// <param name="CreatedAt">Creation time.</param>
public sealed record QualificationAssessmentDto(Guid Id, Guid SupplierId, Guid? OnboardingId, string Status, string? TotalScore, string? Band, string? Outcome, Guid? AssessedBy, DateTime? CompletedAt, string? Notes, IReadOnlyList<QualificationScoreDto> Scores, DateTime? CreatedAt);
