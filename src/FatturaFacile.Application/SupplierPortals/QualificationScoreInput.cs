// <copyright file="QualificationScoreInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A score as sent.</summary>
/// <param name="CriterionId">The criterion.</param>
/// <param name="Score">The score.</param>
/// <param name="Notes">The notes.</param>
public sealed record QualificationScoreInput(Guid CriterionId, decimal Score, string? Notes);
