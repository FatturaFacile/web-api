// <copyright file="AttendanceEntryInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Single member attendance entry submitted by an instructor.
/// </summary>
/// <param name="MemberId">The member identifier.</param>
/// <param name="Status">The attendance status ("present" or "absent").</param>
public sealed record AttendanceEntryInput(
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("status")] string Status);
