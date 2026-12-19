// <copyright file="TalentViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The shapes in which the teams, reviews, training and certifications are shown.</summary>
public static class TalentViews
{
    /// <summary>Shows a team.</summary>
    /// <param name="team">The team.</param>
    /// <returns>The team as the API shows it.</returns>
    public static TeamDto TeamOf(Team team)
    {
        ArgumentNullException.ThrowIfNull(team);
        return new TeamDto { Id = team.Id, Code = team.Code, Name = team.Name, IsActive = team.IsActive, DepartmentId = team.DepartmentId };
    }

    /// <summary>Shows a performance review.</summary>
    /// <param name="review">The review.</param>
    /// <returns>The review as the API shows it.</returns>
    public static PerformanceReviewDto ReviewOf(PerformanceReview review)
    {
        ArgumentNullException.ThrowIfNull(review);
        return new PerformanceReviewDto
        {
            Id = review.Id,
            ReviewNumber = review.ReviewNumber,
            EmployeeId = review.EmployeeId,
            ReviewerEmployeeId = review.ReviewerEmployeeId,
            ReviewPeriod = review.ReviewPeriod,
            ReviewType = review.ReviewType,
            ReviewDate = review.ReviewDate,
            OverallRating = review.OverallRating,
            GoalsScore = review.GoalsScore,
            CompetenciesScore = review.CompetenciesScore,
            Status = review.Status,
            PromotionRecommended = review.PromotionRecommended,
            RecommendedJobGradeId = review.RecommendedJobGradeId,
            RecommendedSalaryIncreasePercent = review.RecommendedSalaryIncreasePercent,
            CareerPathNotes = review.CareerPathNotes,
            SuccessorReadiness = review.SuccessorReadiness,
            Goals = Parse(review.Goals),
            Competencies = Parse(review.Competencies),
            Strengths = review.Strengths,
            ImprovementAreas = review.ImprovementAreas,
            IsLocked = review.IsLocked,
            CompletedAt = review.CompletedAt,
        };
    }

    /// <summary>Shows a training course.</summary>
    /// <param name="course">The course.</param>
    /// <returns>The course as the API shows it.</returns>
    public static TrainingCourseDto CourseOf(TrainingCourse course)
    {
        ArgumentNullException.ThrowIfNull(course);
        return new TrainingCourseDto
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            Title = course.Title,
            Category = course.Category,
            Provider = course.Provider,
            DurationHours = course.DurationHours,
            CostPerParticipant = course.CostPerParticipant,
            Currency = course.Currency,
            ValidityMonths = course.ValidityMonths,
            IsMandatoryCompliance = course.IsMandatoryCompliance,
            IsActive = course.IsActive,
        };
    }

    /// <summary>Shows a training record.</summary>
    /// <param name="record">The record.</param>
    /// <returns>The record as the API shows it.</returns>
    public static TrainingRecordDto RecordOf(TrainingRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new TrainingRecordDto
        {
            Id = record.Id,
            EnrollmentNumber = record.EnrollmentNumber,
            EmployeeId = record.EmployeeId,
            CourseId = record.CourseId,
            Status = record.Status,
            AssignedDate = record.AssignedDate,
            ScheduledDate = record.ScheduledDate,
            CompletedDate = record.CompletedDate,
            Score = record.Score,
            CostAmount = record.CostAmount,
            Currency = record.Currency,
            CertificateIssued = record.CertificateIssued,
            Notes = record.Notes,
        };
    }

    /// <summary>Shows a certification.</summary>
    /// <param name="certification">The certification.</param>
    /// <returns>The certification as the API shows it.</returns>
    public static CertificationDto CertificationOf(Certification certification)
    {
        ArgumentNullException.ThrowIfNull(certification);
        return new CertificationDto
        {
            Id = certification.Id,
            EmployeeId = certification.EmployeeId,
            CourseId = certification.CourseId,
            Code = certification.Code,
            Name = certification.Name,
            CertificateNumber = certification.CertificateNumber,
            IssuingAuthority = certification.IssuingAuthority,
            IssueDate = certification.IssueDate,
            ExpiryDate = certification.ExpiryDate,
            Status = certification.Status,
            IsMandatory = certification.IsMandatory,
            RenewalAlertSentAt = certification.RenewalAlertSentAt,
        };
    }

    private static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
