// <copyright file="CourseAttendanceListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Grid columns of the attendance of a course.</summary>
public static class CourseAttendanceListing
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<AssociationAttendance> Columns { get; } = new GridColumnMap<AssociationAttendance>()
        .Add("attended_on", x => x.AttendedOn)
        .Add("member_id", x => x.MemberId)
        .Add("status", x => x.Status);
}
