// <copyright file="TalentListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>The columns of the talent and training lists a grid can sort and filter by.</summary>
public static class TalentListing
{
    /// <summary>Gets the columns of the teams.</summary>
    public static GridColumnMap<Team> Teams { get; } = new GridColumnMap<Team>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("is_active", x => x.IsActive)
        .Add("department_id", x => x.DepartmentId);

    /// <summary>Gets the columns of the performance reviews.</summary>
    public static GridColumnMap<PerformanceReview> Reviews { get; } = new GridColumnMap<PerformanceReview>()
        .Add("id", x => x.Id)
        .Add("review_number", x => x.ReviewNumber)
        .Add("employee_id", x => x.EmployeeId)
        .Add("review_period", x => x.ReviewPeriod)
        .Add("review_type", x => x.ReviewType)
        .Add("review_date", x => x.ReviewDate)
        .Add("overall_rating", x => x.OverallRating)
        .Add("status", x => x.Status);

    /// <summary>Gets the columns of the training courses.</summary>
    public static GridColumnMap<TrainingCourse> Courses { get; } = new GridColumnMap<TrainingCourse>()
        .Add("id", x => x.Id)
        .Add("course_code", x => x.CourseCode)
        .Add("title", x => x.Title)
        .Add("category", x => x.Category)
        .Add("provider", x => x.Provider)
        .Add("is_mandatory_compliance", x => x.IsMandatoryCompliance)
        .Add("is_active", x => x.IsActive);

    /// <summary>Gets the columns of the training records.</summary>
    public static GridColumnMap<TrainingRecord> Records { get; } = new GridColumnMap<TrainingRecord>()
        .Add("id", x => x.Id)
        .Add("enrollment_number", x => x.EnrollmentNumber)
        .Add("employee_id", x => x.EmployeeId)
        .Add("course_id", x => x.CourseId)
        .Add("status", x => x.Status)
        .Add("assigned_date", x => x.AssignedDate)
        .Add("completed_date", x => x.CompletedDate);

    /// <summary>Gets the columns of the certifications.</summary>
    public static GridColumnMap<Certification> Certifications { get; } = new GridColumnMap<Certification>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("status", x => x.Status)
        .Add("expiry_date", x => x.ExpiryDate)
        .Add("is_mandatory", x => x.IsMandatory);
}
