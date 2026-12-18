// <copyright file="RpSkillColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The grid columns of the skills.</summary>
public static class RpSkillColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<RpSkill> Map { get; } = new GridColumnMap<RpSkill>()
        .Add("category", x => x.Category)
        .Add("skill_name", x => x.SkillName)
        .Add("requires_certification", x => x.RequiresCertification)
        .Add("created_at", x => x.CreatedAt);
}
