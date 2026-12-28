// <copyright file="CustomsArchiveResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>The outcome of archiving a decision.</summary>
/// <param name="Decision">The archived decision.</param>
/// <param name="IsNew">Whether it was not in the archive yet.</param>
public sealed record CustomsArchiveResult(CustomsAssessmentDecision Decision, bool IsNew);
