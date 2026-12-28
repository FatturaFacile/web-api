// <copyright file="AttendanceEntryResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Recorded attendance entry returned by the instructor attendance endpoint.
/// </summary>
/// <param name="MemberId">The member identifier.</param>
/// <param name="Status">The recorded status ("present" or "absent").</param>
/// <param name="PackageExhausted">Whether the lesson package had no lessons left.</param>
public sealed record AttendanceEntryResultDto(
    [property: JsonPropertyName("member_id")] Guid MemberId,
    [property: JsonPropertyName("status")] string Status,
    [property: JsonPropertyName("package_exhausted")] bool PackageExhausted);
