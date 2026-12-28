// <copyright file="BookingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>A booking of a resource.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ResourceId">The resource.</param>
/// <param name="MemberId">The member.</param>
/// <param name="CourseId">The course.</param>
/// <param name="Title">The title.</param>
/// <param name="StartsAt">The start.</param>
/// <param name="EndsAt">The end.</param>
/// <param name="Status">The status.</param>
public sealed record BookingDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("resource_id")] Guid ResourceId,
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("course_id")] Guid? CourseId,
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("starts_at")] DateTime StartsAt,
    [property: JsonPropertyName("ends_at")] DateTime EndsAt,
    [property: JsonPropertyName("status")] string Status);
