// <copyright file="ClassroomDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// The teacher view of a cohort.
/// </summary>
/// <param name="Cohort">The cohort.</param>
/// <param name="Assignments">The assigned tracks.</param>
/// <param name="Students">The students.</param>
public sealed record ClassroomDashboardDto(
    ClassroomDashboardCohortDto Cohort,
    IReadOnlyList<ClassroomDashboardAssignmentDto> Assignments,
    IReadOnlyList<ClassroomDashboardStudentDto> Students);
