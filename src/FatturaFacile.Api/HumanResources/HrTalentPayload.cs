// <copyright file="HrTalentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.HumanResources.Talent;
using FluentValidation;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Reads the request bodies of the performance reviews, the training and the certifications.</summary>
public static class HrTalentPayload
{
    /// <summary>Reads the body of <see cref="SubmitPerformanceReviewCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitPerformanceReviewCommand> ReviewAsync(JsonElement body, IValidator<SubmitPerformanceReviewCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitPerformanceReviewCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            ReviewerEmployeeId = reader.ReadGuid(body, "reviewer_employee_id"),
            ReviewPeriod = reader.ReadString(body, "review_period"),
            ReviewType = reader.ReadString(body, "review_type"),
            GoalsScore = reader.ReadDecimal(body, "goals_score"),
            CompetenciesScore = reader.ReadDecimal(body, "competencies_score"),
            PromotionRecommended = reader.ReadBoolean(body, "promotion_recommended"),
            RecommendedJobGradeId = reader.ReadGuid(body, "recommended_job_grade_id"),
            RecommendedSalaryIncreasePercent = reader.ReadDecimal(body, "recommended_salary_increase_percent"),
            SuccessorReadiness = reader.ReadString(body, "successor_readiness"),
            Goals = reader.ReadStructure(body, "goals"),
            Competencies = reader.ReadStructure(body, "competencies"),
            Strengths = reader.ReadString(body, "strengths"),
            ImprovementAreas = reader.ReadString(body, "improvement_areas"),
            CareerPathNotes = reader.ReadString(body, "career_path_notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateTrainingCourseCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateTrainingCourseCommand> CourseAsync(JsonElement body, IValidator<CreateTrainingCourseCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateTrainingCourseCommand
        {
            CourseCode = reader.ReadString(body, "course_code"),
            Title = reader.ReadString(body, "title"),
            Category = reader.ReadString(body, "category"),
            Provider = reader.ReadString(body, "provider"),
            DurationHours = reader.ReadDecimal(body, "duration_hours"),
            CostPerParticipant = reader.ReadDecimal(body, "cost_per_participant"),
            ValidityMonths = reader.ReadInt(body, "validity_months"),
            IsMandatoryCompliance = reader.ReadBoolean(body, "is_mandatory_compliance"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AssignTrainingCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignTrainingCommand> AssignAsync(JsonElement body, IValidator<AssignTrainingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignTrainingCommand
        {
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            CourseId = reader.ReadGuid(body, "course_id"),
            ScheduledDate = reader.ReadDateOnly(body, "scheduled_date"),
            OverrideCost = reader.ReadDecimal(body, "override_cost"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CompleteTrainingCommand"/>.</summary>
    /// <param name="id">The training record.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteTrainingCommand> CompleteAsync(Guid id, JsonElement? body, IValidator<CompleteTrainingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteTrainingCommand { Id = id, Score = reader.ReadDecimal(JsonBody.OrEmpty(body), "score") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ScanExpiringCertificationsCommand"/>.</summary>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ScanExpiringCertificationsCommand> ScanAsync(JsonElement? body, IValidator<ScanExpiringCertificationsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ScanExpiringCertificationsCommand { WithinDays = reader.ReadInt(JsonBody.OrEmpty(body), "within_days") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
