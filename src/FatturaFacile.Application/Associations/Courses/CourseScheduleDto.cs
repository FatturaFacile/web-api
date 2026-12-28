// <copyright file="CourseScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>When a course meets.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Pattern">daily, weekday or date.</param>
/// <param name="Weekday">ISO weekday, 1 is Monday.</param>
/// <param name="OnDate">The single date.</param>
/// <param name="StartsAt">Start time, HH:mm.</param>
/// <param name="EndsAt">End time, HH:mm.</param>
/// <param name="ResourceId">The resource.</param>
public sealed record CourseScheduleDto(
    Guid Id,
    string Pattern,
    int? Weekday,
    DateOnly? OnDate,
    string StartsAt,
    string EndsAt,
    Guid? ResourceId);
