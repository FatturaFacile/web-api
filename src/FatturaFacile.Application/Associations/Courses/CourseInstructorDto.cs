// <copyright file="CourseInstructorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>An instructor of a course.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="MemberId">The member.</param>
/// <param name="Name">The display name.</param>
/// <param name="ValidFrom">Start of the assignment.</param>
/// <param name="ValidTo">End of the assignment.</param>
public sealed record CourseInstructorDto(
    Guid Id,
    Guid MemberId,
    string? Name,
    DateOnly? ValidFrom,
    DateOnly? ValidTo);
