// <copyright file="SubmitPerformanceReviewCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="SubmitPerformanceReviewCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="reviews">The performance reviews.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitPerformanceReviewCommandHandler(IRepository<Employee> employees, IRepository<PerformanceReview> reviews, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<SubmitPerformanceReviewCommand, PerformanceReviewDto>
{
    /// <summary>The weight of the goals in the overall rating.</summary>
    public const decimal GoalsWeight = 0.60m;

    /// <summary>The weight of the competencies in the overall rating.</summary>
    public const decimal CompetenciesWeight = 0.40m;

    /// <inheritdoc/>
    public Task<PerformanceReviewDto> Handle(SubmitPerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string JsonList(JsonElement? value) => value is { } element ? element.GetRawText() : "[]";

    private async Task<PerformanceReviewDto> HandleCoreAsync(SubmitPerformanceReviewCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(request.EmployeeId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var goals = request.GoalsScore.Value!.Value;
        var competencies = request.CompetenciesScore.Value!.Value;
        var today = TalentDates.Today(clock);
        var review = new PerformanceReview
        {
            EmployeeId = employee.Id,
            ReviewerEmployeeId = request.ReviewerEmployeeId.Or(fallback: null) ?? employee.ManagerId,
            ReviewNumber = TalentNumbers.Review(today),
            ReviewPeriod = request.ReviewPeriod.Value!.Trim(),
            ReviewType = request.ReviewType.Or(fallback: null) ?? PerformanceReviewTypes.Annual,
            ReviewDate = today,
            OverallRating = Math.Round((goals * GoalsWeight) + (competencies * CompetenciesWeight), 2, MidpointRounding.AwayFromZero),
            GoalsScore = goals,
            CompetenciesScore = competencies,
            Status = PerformanceReviewStatuses.Submitted,
            PromotionRecommended = request.PromotionRecommended.Or(fallback: null) ?? false,
            RecommendedJobGradeId = request.RecommendedJobGradeId.Or(fallback: null),
            RecommendedSalaryIncreasePercent = request.RecommendedSalaryIncreasePercent.Or(fallback: null) ?? 0m,
            CareerPathNotes = request.CareerPathNotes.Or(fallback: null),
            SuccessorReadiness = request.SuccessorReadiness.Or(fallback: null),
            Goals = JsonList(request.Goals.Or(fallback: null)),
            Competencies = JsonList(request.Competencies.Or(fallback: null)),
            Strengths = request.Strengths.Or(fallback: null),
            ImprovementAreas = request.ImprovementAreas.Or(fallback: null),
        };
        await reviews.AddAsync(review, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TalentViews.ReviewOf(review);
    }
}
