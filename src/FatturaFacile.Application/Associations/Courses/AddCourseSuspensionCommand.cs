// <copyright file="AddCourseSuspensionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Pauses a course between two dates.</summary>
/// <param name="CourseId">The course.</param>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Reason">The reason.</param>
public sealed record AddCourseSuspensionCommand(
    Guid CourseId,
    DateOnly? StartsOn,
    DateOnly? EndsOn,
    string? Reason) : IRequest<CourseSuspensionDto>;
