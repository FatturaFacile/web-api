// <copyright file="GetMemberCalendarQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Lists lesson and event occurrences for a member in a date range.
/// </summary>
/// <param name="AreaToken">The X-Area-Token header value.</param>
/// <param name="MemberId">The member identifier.</param>
/// <param name="From">Optional inclusive start date (defaults to today).</param>
/// <param name="To">Optional inclusive end date (defaults to From + 1 month, capped at From + 6 months).</param>
public sealed record GetMemberCalendarQuery(
    string? AreaToken,
    Guid MemberId,
    DateOnly? From,
    DateOnly? To) : IRequest<IReadOnlyList<CourseOccurrenceDto>>;
