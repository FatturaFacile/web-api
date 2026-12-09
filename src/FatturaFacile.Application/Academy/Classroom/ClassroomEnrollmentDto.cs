// <copyright file="ClassroomEnrollmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// The enrollment of the caller.
/// </summary>
/// <param name="CohortId">The cohort.</param>
/// <param name="EnrolledAt">When the caller joined.</param>
public sealed record ClassroomEnrollmentDto(Guid CohortId, DateTime EnrolledAt);
