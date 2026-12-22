// <copyright file="ListInstructorParticipantsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Lists enrolled participants of a course taught by the authenticated instructor.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="CourseId">The course identifier.</param>
public sealed record ListInstructorParticipantsQuery(string? AreaToken, Guid CourseId)
    : IRequest<IReadOnlyList<InstructorParticipantDto>>;
