// <copyright file="ClassroomDashboardStudentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// A student on the assigned tracks.
/// </summary>
/// <param name="UserId">The student.</param>
/// <param name="Name">The name.</param>
/// <param name="EnrolledAt">When the student joined.</param>
/// <param name="MissionsStarted">The missions with progress.</param>
/// <param name="MissionsCompleted">The completed missions.</param>
/// <param name="MissionsTotal">The missions of the assigned tracks.</param>
/// <param name="TotalXp">The experience points.</param>
/// <param name="Certificates">The certificate codes.</param>
public sealed record ClassroomDashboardStudentDto(
    Guid UserId,
    string Name,
    DateTime EnrolledAt,
    int MissionsStarted,
    int MissionsCompleted,
    int MissionsTotal,
    int TotalXp,
    IReadOnlyList<string> Certificates);
