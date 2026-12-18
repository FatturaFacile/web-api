// <copyright file="RpSkillValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation.Results;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The rules of a skill.</summary>
public static class RpSkillValidation
{
    /// <summary>Checks the sent fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    public static void Check(ICollection<ValidationFailure> failures, RpSkillFields fields)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "category", fields.Category, Presence.Required, 60);
        ContractRules.Text(failures, "skill_name", fields.SkillName, Presence.Required, 150);
        ContractRules.Text(failures, "certification_code", fields.CertificationCode, Presence.Optional, 60);
        if (fields.RequiresCertification.Or(fallback: null) == true && string.IsNullOrWhiteSpace(fields.CertificationCode.Or(fallback: null)))
        {
            ContractRules.Add(failures, "certification_code", "The certification code field is required.");
        }
    }

    /// <summary>Checks that the name is free in its category.</summary>
    /// <param name="skills">The skills.</param>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="ignore">The skill being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task UniqueAsync(IRepository<RpSkill> skills, ICollection<ValidationFailure> failures, RpSkillFields fields, Guid ignore, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(skills);
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return UniqueCoreAsync(skills, failures, fields, ignore, cancellationToken);
    }

    private static async Task UniqueCoreAsync(IRepository<RpSkill> skills, ICollection<ValidationFailure> failures, RpSkillFields fields, Guid ignore, CancellationToken cancellationToken)
    {
        var category = fields.Category.Or(fallback: null);
        var name = fields.SkillName.Or(fallback: null);
        if (category is not null && name is not null
            && await skills.AnyAsync(s => s.Category == category && s.SkillName == name && s.Id != ignore, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "skill_name", "The skill name has already been taken.");
        }
    }
}
