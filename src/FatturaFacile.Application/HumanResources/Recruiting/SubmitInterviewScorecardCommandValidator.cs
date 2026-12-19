// <copyright file="SubmitInterviewScorecardCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="SubmitInterviewScorecardCommand"/>.</summary>
public sealed class SubmitInterviewScorecardCommandValidator : AbstractValidator<SubmitInterviewScorecardCommand>
{
    /// <summary>The most criteria a scorecard can have.</summary>
    public const int MaximumCriteria = 30;

    /// <summary>Initializes a new instance of the <see cref="SubmitInterviewScorecardCommandValidator"/> class.</summary>
    public SubmitInterviewScorecardCommandValidator()
    {
        this.Check<SubmitInterviewScorecardCommand>((command, failures) =>
        {
            ContractRules.OneOf(failures, "stage", command.Stage, Presence.Required, ApplicationStages.Interview);
            ContractRules.OneOf(failures, "recommendation", command.Recommendation, Presence.Required, ScorecardRecommendations.All);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 20_000);
            Criteria(failures, command);
        });
    }

    private static void Criteria(ICollection<FluentValidation.Results.ValidationFailure> failures, SubmitInterviewScorecardCommand command)
    {
        if (command.CriteriaScores.Value is not { } criteria)
        {
            ContractRules.Add(failures, "criteria_scores", "The criteria scores field is required.");
            return;
        }

        if (criteria.Count is 0 or > MaximumCriteria)
        {
            ContractRules.Add(failures, "criteria_scores", criteria.Count == 0 ? "The criteria scores field is required." : $"The criteria scores field must not have more than {MaximumCriteria.ToString(CultureInfo.InvariantCulture)} items.");
            return;
        }

        for (var index = 0; index < criteria.Count; index++)
        {
            var prefix = $"criteria_scores.{index.ToString(CultureInfo.InvariantCulture)}";
            ContractRules.Text(failures, $"{prefix}.criterion", criteria[index].Criterion, Presence.Required, 120);
            ContractRules.Text(failures, $"{prefix}.comment", criteria[index].Comment, Presence.Optional, 2000);
            if (ContractRules.Filled(failures, $"{prefix}.score", criteria[index].Score, Presence.Required) && criteria[index].Score.Value!.Value is < 1 or > 5)
            {
                ContractRules.Add(failures, $"{prefix}.score", $"The {prefix.Replace('_', ' ')}.score field must be between 1 and 5.");
            }
        }
    }
}
