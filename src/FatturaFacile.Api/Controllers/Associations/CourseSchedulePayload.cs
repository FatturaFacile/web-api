// <copyright file="CourseSchedulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a lesson time.</summary>
/// <param name="Pattern">daily, weekday or date.</param>
/// <param name="Weekday">ISO weekday.</param>
/// <param name="OnDate">The single date.</param>
/// <param name="StartsAt">Start time, HH:mm.</param>
/// <param name="EndsAt">End time, HH:mm.</param>
/// <param name="ResourceId">The resource.</param>
public sealed record CourseSchedulePayload(
    [property: JsonPropertyName("pattern")] string? Pattern,
    [property: JsonPropertyName("weekday")] int? Weekday,
    [property: JsonPropertyName("on_date")] DateOnly? OnDate,
    [property: JsonPropertyName("starts_at")] string? StartsAt,
    [property: JsonPropertyName("ends_at")] string? EndsAt,
    [property: JsonPropertyName("resource_id")] Guid? ResourceId);
