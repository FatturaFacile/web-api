// <copyright file="CourseEnrolmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>A participant of a course.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CourseId">The course.</param>
/// <param name="MemberId">The member.</param>
/// <param name="Status">enrolled, waitlisted or withdrawn.</param>
/// <param name="WaitlistPosition">The place in the waiting list.</param>
/// <param name="EnrolledOn">The enrolment date.</param>
/// <param name="WithdrawnOn">The withdrawal date.</param>
public sealed record CourseEnrolmentDto(
    Guid Id,
    Guid CourseId,
    Guid MemberId,
    string Status,
    int? WaitlistPosition,
    DateOnly EnrolledOn,
    DateOnly? WithdrawnOn);
