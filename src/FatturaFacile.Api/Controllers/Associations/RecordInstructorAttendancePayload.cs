// <copyright file="RecordInstructorAttendancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Associations.MemberArea;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Request payload for POST /api/v1/association-area/instructor/courses/{id}/attendance.
/// </summary>
/// <param name="Date">The lesson date.</param>
/// <param name="Entries">The attendance entries.</param>
public sealed record RecordInstructorAttendancePayload(
    [property: JsonRequired, JsonPropertyName("date")] DateOnly Date,
    [property: JsonPropertyName("entries")] IReadOnlyList<AttendanceEntryInput> Entries);
