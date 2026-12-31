// <copyright file="BookLessonsResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>The result of booking the lessons of a course.</summary>
/// <param name="Bookings">The bookings created.</param>
public sealed record BookLessonsResultDto(
    int Bookings);
