// <copyright file="QualificationAssessmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A new assessment as sent.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="OnboardingId">The onboarding.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Scores">The first scores.</param>
public sealed record QualificationAssessmentInput(Guid? SupplierId, Guid? OnboardingId, string? Notes, IReadOnlyList<QualificationScoreInput>? Scores);
