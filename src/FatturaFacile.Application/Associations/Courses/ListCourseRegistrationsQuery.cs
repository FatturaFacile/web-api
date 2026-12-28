// <copyright file="ListCourseRegistrationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Lists the registrations of an event.</summary>
/// <param name="CourseId">The course.</param>
public sealed record ListCourseRegistrationsQuery(
    Guid CourseId) : IRequest<IReadOnlyList<EventRegistrationDto>>;
