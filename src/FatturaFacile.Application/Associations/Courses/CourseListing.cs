// <copyright file="CourseListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Grid columns and mapping of the courses.</summary>
public static class CourseListing
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<AssociationCourse> Columns { get; } = new GridColumnMap<AssociationCourse>()
        .Add("starts_on", x => x.StartsOn)
        .Add("ends_on", x => x.EndsOn)
        .Add("title", x => x.Title)
        .Add("code", x => x.Code)
        .Add("kind", x => x.Kind)
        .Add("status", x => x.Status)
        .Add("discipline_id", x => x.DisciplineId)
        .Add("year_id", x => x.YearId);

    /// <summary>Maps a course.</summary>
    /// <param name="row">The course.</param>
    /// <returns>The DTO.</returns>
    public static CourseDto ToDto(AssociationCourse row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new CourseDto(
            row.Id,
            row.Kind,
            row.Code,
            row.Title,
            row.Description,
            row.Location,
            row.YearId,
            row.DisciplineId,
            row.DepartmentId,
            row.ResourceId,
            row.AccessAreaId,
            row.CostCenterId,
            row.FeePlanId,
            row.StartsOn,
            row.EndsOn,
            row.Capacity,
            row.WaitlistEnabled,
            row.AutoCloseWhenFull,
            row.RegistrationsOpen,
            row.RequiredCertificate,
            row.Status);
    }

    /// <summary>Maps an enrolment.</summary>
    /// <param name="row">The enrolment.</param>
    /// <returns>The DTO.</returns>
    public static CourseEnrolmentDto ToDto(AssociationCourseEnrolment row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new CourseEnrolmentDto(row.Id, row.CourseId, row.MemberId, row.Status, row.WaitlistPosition, row.EnrolledOn, row.WithdrawnOn);
    }
}
