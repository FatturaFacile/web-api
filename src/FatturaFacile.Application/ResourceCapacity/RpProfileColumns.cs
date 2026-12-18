// <copyright file="RpProfileColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the skill profiles.</summary>
public static class RpProfileColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpEmployeeSkillProfile> Map { get; } = new GridColumnMap<RpEmployeeSkillProfile>()
        .Add("employee_id", x => x.EmployeeId)
        .Add("skill_id", x => x.SkillId)
        .Add("proficiency_level", x => x.ProficiencyLevel)
        .Add("valid_until_date", x => x.ValidUntilDate)
        .Add("created_at", x => x.CreatedAt);
}
