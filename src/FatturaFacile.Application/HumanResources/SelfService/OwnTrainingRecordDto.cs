// <copyright file="OwnTrainingRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>An own enrollment in a training course.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CourseCode">The code of the course.</param>
/// <param name="CourseTitle">The title of the course.</param>
/// <param name="Category">The category of the course.</param>
/// <param name="Status">The status.</param>
/// <param name="AssignedDate">The day the course was assigned.</param>
/// <param name="ScheduledDate">The day the course is scheduled.</param>
/// <param name="CompletedDate">The day the course was completed.</param>
public sealed record OwnTrainingRecordDto(
    Guid Id,
    string? CourseCode,
    string? CourseTitle,
    string? Category,
    string Status,
    DateOnly AssignedDate,
    DateOnly? ScheduledDate,
    DateOnly? CompletedDate);
