// <copyright file="RpSkillChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Writes the sent fields on a skill.</summary>
public static class RpSkillChanges
{
    /// <summary>Applies validated fields.</summary>
    /// <param name="skill">The skill.</param>
    /// <param name="fields">The fields.</param>
    public static void Apply(RpSkill skill, RpSkillFields fields)
    {
        ArgumentNullException.ThrowIfNull(skill);
        ArgumentNullException.ThrowIfNull(fields);
        skill.Category = fields.Category.Or(fallback: null)!;
        skill.SkillName = fields.SkillName.Or(fallback: null)!;
        skill.RequiresCertification = fields.RequiresCertification.Or(fallback: null) == true;
        skill.CertificationCode = skill.RequiresCertification ? fields.CertificationCode.Or(fallback: null) : null;
    }
}
