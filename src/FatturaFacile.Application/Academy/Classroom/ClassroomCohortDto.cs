// <copyright file="ClassroomCohortDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// A cohort.
/// </summary>
/// <param name="Id">The cohort.</param>
/// <param name="Name">The name.</param>
/// <param name="JoinCode">The join code.</param>
/// <param name="TeacherId">The teacher.</param>
/// <param name="CreatedAt">When it was created.</param>
public sealed record ClassroomCohortDto(Guid Id, string Name, string JoinCode, Guid TeacherId, DateTime? CreatedAt)
{
    /// <summary>Maps a cohort.</summary>
    /// <param name="cohort">The cohort.</param>
    /// <returns>The DTO.</returns>
    public static ClassroomCohortDto From(ClassroomCohort cohort)
    {
        ArgumentNullException.ThrowIfNull(cohort);
        return new ClassroomCohortDto(cohort.Id, cohort.Name, cohort.JoinCode, cohort.TeacherId, cohort.CreatedAt);
    }
}
