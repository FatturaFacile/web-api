// <copyright file="SubmitPerformanceReviewCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Submits the performance review of an employee: the overall rating weighs the goals 60% and the competencies 40%.</summary>
public sealed record SubmitPerformanceReviewCommand : ICommand<PerformanceReviewDto>, ITransactionalRequest
{
    /// <summary>Gets the employee under review.</summary>
    public Optional<Guid?> EmployeeId { get; init; }

    /// <summary>Gets the reviewing employee; the manager of the employee when left out.</summary>
    public Optional<Guid?> ReviewerEmployeeId { get; init; }

    /// <summary>Gets the period under review.</summary>
    public Optional<string?> ReviewPeriod { get; init; }

    /// <summary>Gets the type of review (annual when left out).</summary>
    public Optional<string?> ReviewType { get; init; }

    /// <summary>Gets the goals score, 1 to 5.</summary>
    public Optional<decimal?> GoalsScore { get; init; }

    /// <summary>Gets the competencies score, 1 to 5.</summary>
    public Optional<decimal?> CompetenciesScore { get; init; }

    /// <summary>Gets a value indicating whether a promotion is recommended.</summary>
    public Optional<bool?> PromotionRecommended { get; init; }

    /// <summary>Gets the job grade recommended.</summary>
    public Optional<Guid?> RecommendedJobGradeId { get; init; }

    /// <summary>Gets the recommended salary increase, in percent.</summary>
    public Optional<decimal?> RecommendedSalaryIncreasePercent { get; init; }

    /// <summary>Gets the readiness to succeed.</summary>
    public Optional<string?> SuccessorReadiness { get; init; }

    /// <summary>Gets the goals assessed.</summary>
    public Optional<JsonElement?> Goals { get; init; }

    /// <summary>Gets the competencies assessed.</summary>
    public Optional<JsonElement?> Competencies { get; init; }

    /// <summary>Gets the strengths.</summary>
    public Optional<string?> Strengths { get; init; }

    /// <summary>Gets the areas of improvement.</summary>
    public Optional<string?> ImprovementAreas { get; init; }

    /// <summary>Gets the notes on the career path.</summary>
    public Optional<string?> CareerPathNotes { get; init; }
}
