// <copyright file="RecordCourseAttendancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.MemberArea;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The attendance of a day.</summary>
/// <param name="Date">The lesson day.</param>
/// <param name="Entries">The entries.</param>
public sealed record RecordCourseAttendancePayload(
    DateOnly? Date,
    IReadOnlyList<AttendanceEntryInput>? Entries);
