// <copyright file="CourseOccurrenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// A scheduled lesson or event occurrence on a member's calendar.
/// </summary>
/// <param name="CourseId">The course identifier.</param>
/// <param name="Title">The course title.</param>
/// <param name="Date">The lesson date (yyyy-MM-dd).</param>
/// <param name="StartsAt">The start time (HH:mm).</param>
/// <param name="EndsAt">The end time (HH:mm).</param>
/// <param name="ResourceId">Optional assigned resource identifier.</param>
/// <param name="Suspended">Whether the lesson falls within a course suspension.</param>
public sealed record CourseOccurrenceDto(
    [property: JsonPropertyName("course_id")] Guid CourseId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("date")] string Date,
    [property: JsonPropertyName("starts_at")] string StartsAt,
    [property: JsonPropertyName("ends_at")] string EndsAt,
    [property: JsonPropertyName("resource_id")] Guid? ResourceId,
    [property: JsonPropertyName("suspended")] bool Suspended);
