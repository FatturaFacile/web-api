// <copyright file="RecordInstructorAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Records attendance for a lesson day of a course taught by the authenticated instructor.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="CourseId">The course identifier.</param>
/// <param name="Date">The lesson date.</param>
/// <param name="Entries">The attendance entries.</param>
public sealed record RecordInstructorAttendanceCommand(
    string? AreaToken,
    Guid CourseId,
    DateOnly Date,
    IReadOnlyList<AttendanceEntryInput> Entries) : IRequest<IReadOnlyList<AttendanceEntryResultDto>>;
