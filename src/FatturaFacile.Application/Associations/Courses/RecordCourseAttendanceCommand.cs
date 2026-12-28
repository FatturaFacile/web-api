// <copyright file="RecordCourseAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Records the attendance of a day, on behalf of the staff.</summary>
/// <param name="Id">The course.</param>
/// <param name="Date">The lesson day.</param>
/// <param name="Entries">The entries.</param>
public sealed record RecordCourseAttendanceCommand(
    Guid Id,
    DateOnly? Date,
    IReadOnlyList<AttendanceEntryInput>? Entries) : IRequest<IReadOnlyList<AttendanceEntryResultDto>>;
