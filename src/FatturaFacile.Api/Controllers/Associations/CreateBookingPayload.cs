// <copyright file="CreateBookingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A booking.</summary>
/// <param name="ResourceId">The resource.</param>
/// <param name="StartsAt">The start.</param>
/// <param name="EndsAt">The end.</param>
/// <param name="MemberId">The member.</param>
/// <param name="CourseId">The course.</param>
/// <param name="Title">The title.</param>
public sealed record CreateBookingPayload(
    [property: JsonPropertyName("resource_id")] Guid? ResourceId,
    [property: JsonPropertyName("starts_at")] DateTime? StartsAt,
    [property: JsonPropertyName("ends_at")] DateTime? EndsAt,
    [property: JsonPropertyName("member_id")] Guid? MemberId,
    [property: JsonPropertyName("course_id")] Guid? CourseId,
    [property: JsonPropertyName("title")] string? Title);
