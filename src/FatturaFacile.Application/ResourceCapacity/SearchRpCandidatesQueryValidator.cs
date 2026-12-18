// <copyright file="SearchRpCandidatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="SearchRpCandidatesQuery"/>.</summary>
public sealed class SearchRpCandidatesQueryValidator : AbstractValidator<SearchRpCandidatesQuery>
{
    private const int MaxRequirements = 20;

    /// <summary>Initializes a new instance of the <see cref="SearchRpCandidatesQueryValidator"/> class.</summary>
    /// <param name="skills">The skills.</param>
    public SearchRpCandidatesQueryValidator(IRepository<RpSkill> skills)
    {
        this.Check<SearchRpCandidatesQuery>((query, failures) =>
        {
            var start = query.StartDate.Or(fallback: null);
            var end = query.EndDate.Or(fallback: null);
            _ = ContractRules.Filled(failures, "start_date", query.StartDate, Presence.Required);
            _ = ContractRules.Filled(failures, "end_date", query.EndDate, Presence.Required);
            ClmValidation.NotBefore(failures, "end_date", end, start, "start_date");
            if (start is { } first && end is { } last && last.DayNumber - first.DayNumber > RpWindowRules.MaxDays)
            {
                ContractRules.Add(failures, "end_date", $"The end date field must be within {RpWindowRules.MaxDays.ToString(CultureInfo.InvariantCulture)} days of start date.");
            }

            ContractRules.Amount(failures, "allocated_hours_per_day", query.AllocatedHoursPerDay, Presence.Required, 0m, 24m, minExclusive: true);
            Requirements(query, failures);
            ClmValidation.Whole(failures, "limit", query.Limit, Presence.Optional, 1, 50);
        });
        this.CheckLookups<SearchRpCandidatesQuery>(async (query, failures, cancellationToken) =>
        {
            var requirements = query.Requirements.Or(fallback: null) ?? [];
            for (var index = 0; index < requirements.Count; index++)
            {
                if (requirements[index].SkillId.Or(fallback: null) is { } skillId && !await skills.AnyAsync(s => s.Id == skillId, cancellationToken).ConfigureAwait(false))
                {
                    ContractRules.Add(failures, $"requirements.{index.ToString(CultureInfo.InvariantCulture)}.skill_id", "The selected skill id is invalid.");
                }
            }
        });
    }

    private static void Requirements(SearchRpCandidatesQuery query, ICollection<FluentValidation.Results.ValidationFailure> failures)
    {
        if (!query.Requirements.HasValue || query.Requirements.Value is null)
        {
            ContractRules.Add(failures, "requirements", "The requirements field must be present.");
            return;
        }

        var requirements = query.Requirements.Value;
        if (requirements.Count > MaxRequirements)
        {
            ContractRules.Add(failures, "requirements", $"The requirements field must not have more than {MaxRequirements.ToString(CultureInfo.InvariantCulture)} items.");
        }

        for (var index = 0; index < requirements.Count; index++)
        {
            var prefix = $"requirements.{index.ToString(CultureInfo.InvariantCulture)}";
            _ = ContractRules.Filled(failures, prefix + ".skill_id", requirements[index].SkillId, Presence.Required);
            ClmValidation.Whole(failures, prefix + ".min_level", requirements[index].MinLevel, Presence.Required, 1, 5);
        }
    }
}
