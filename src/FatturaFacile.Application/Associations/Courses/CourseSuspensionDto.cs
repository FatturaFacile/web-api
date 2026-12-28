// <copyright file="CourseSuspensionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A pause of a course.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Reason">The reason.</param>
public sealed record CourseSuspensionDto(
    Guid Id,
    DateOnly StartsOn,
    DateOnly EndsOn,
    string? Reason);
