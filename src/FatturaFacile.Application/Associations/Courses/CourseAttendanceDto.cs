// <copyright file="CourseAttendanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>The presence of a participant on a day.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CourseId">The course.</param>
/// <param name="MemberId">The member.</param>
/// <param name="AttendedOn">The day.</param>
/// <param name="Status">present or absent.</param>
/// <param name="FeeAssignmentId">The fee the presence counted on.</param>
/// <param name="FeeInstalmentId">The charge of the presence.</param>
/// <param name="RecordedByMemberId">The instructor who recorded it.</param>
/// <param name="RecordedByUserId">The user who recorded it.</param>
public sealed record CourseAttendanceDto(
    Guid Id,
    Guid CourseId,
    Guid MemberId,
    DateOnly AttendedOn,
    string Status,
    Guid? FeeAssignmentId,
    Guid? FeeInstalmentId,
    Guid? RecordedByMemberId,
    Guid? RecordedByUserId);
