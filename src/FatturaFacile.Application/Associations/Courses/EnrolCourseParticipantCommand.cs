// <copyright file="EnrolCourseParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Enrols a person, on the waiting list when the course is full.</summary>
/// <param name="CourseId">The course.</param>
/// <param name="MemberId">The member.</param>
public sealed record EnrolCourseParticipantCommand(
    Guid CourseId,
    Guid? MemberId) : IRequest<CourseEnrolmentDto>;
