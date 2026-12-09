// <copyright file="ClassroomDashboardCohortDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// The cohort of a dashboard.
/// </summary>
/// <param name="Id">The cohort.</param>
/// <param name="Name">The name.</param>
/// <param name="JoinCode">The join code.</param>
/// <param name="TeacherId">The teacher.</param>
public sealed record ClassroomDashboardCohortDto(Guid Id, string Name, string JoinCode, Guid TeacherId);
