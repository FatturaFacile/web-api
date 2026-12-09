// <copyright file="QuoteSchoolBookingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Prices a school trip without booking it. The numbers arrive as the query string text and are validated before they are read.
/// </summary>
/// <param name="PayingStudents">The paying students.</param>
/// <param name="DisabledStudents">The students with a disability, none when empty.</param>
/// <param name="AccompanyingTeachers">The accompanying teachers, none when empty.</param>
/// <param name="WorkshopIds">The workshops, none when empty.</param>
public sealed record QuoteSchoolBookingQuery(
    string? PayingStudents,
    string? DisabledStudents,
    string? AccompanyingTeachers,
    IReadOnlyList<string>? WorkshopIds) : IRequest<SchoolQuoteDto>;
