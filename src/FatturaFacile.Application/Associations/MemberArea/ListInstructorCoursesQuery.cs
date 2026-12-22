// <copyright file="ListInstructorCoursesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Lists courses taught by the authenticated member-area instructor.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
public sealed record ListInstructorCoursesQuery(string? AreaToken) : IRequest<IReadOnlyList<InstructorCourseDto>>;
