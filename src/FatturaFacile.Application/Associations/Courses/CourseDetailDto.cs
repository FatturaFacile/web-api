// <copyright file="CourseDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A course with its calendar rules, instructors and tickets.</summary>
public sealed record CourseDetailDto : CourseDto
{
    /// <summary>Initializes a new instance of the <see cref="CourseDetailDto"/> class.</summary>
    /// <param name="course">The course.</param>
    public CourseDetailDto(CourseDto course)
        : base(course)
    {
    }

    /// <summary>Gets the schedules.</summary>
    public IReadOnlyList<CourseScheduleDto> Schedules { get; init; } = [];

    /// <summary>Gets the suspensions.</summary>
    public IReadOnlyList<CourseSuspensionDto> Suspensions { get; init; } = [];

    /// <summary>Gets the instructors.</summary>
    public IReadOnlyList<CourseInstructorDto> Instructors { get; init; } = [];

    /// <summary>Gets the ticket types.</summary>
    public IReadOnlyList<TicketTypeDto> TicketTypes { get; init; } = [];

    /// <summary>Gets the discipline.</summary>
    public CourseReferenceDto? Discipline { get; init; }

    /// <summary>Gets the department.</summary>
    public CourseReferenceDto? Department { get; init; }

    /// <summary>Gets the resource.</summary>
    public CourseReferenceDto? Resource { get; init; }
}
