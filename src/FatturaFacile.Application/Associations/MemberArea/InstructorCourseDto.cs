// <copyright file="InstructorCourseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Summary of a course assigned to an instructor in the member area.
/// </summary>
/// <param name="Id">The course identifier.</param>
/// <param name="Title">The course title.</param>
/// <param name="Kind">The course kind ("recurring" or "event").</param>
/// <param name="StartsOn">The start date (yyyy-MM-dd).</param>
/// <param name="EndsOn">The optional end date (yyyy-MM-dd).</param>
public sealed record InstructorCourseDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("starts_on")] string StartsOn,
    [property: JsonPropertyName("ends_on")] string? EndsOn);
