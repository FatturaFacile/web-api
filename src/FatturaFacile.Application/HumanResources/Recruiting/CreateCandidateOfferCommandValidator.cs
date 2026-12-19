// <copyright file="CreateCandidateOfferCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="CreateCandidateOfferCommand"/>.</summary>
public sealed class CreateCandidateOfferCommandValidator : AbstractValidator<CreateCandidateOfferCommand>
{
    /// <summary>The most weekly hours of an offer.</summary>
    public const decimal MaximumWeeklyHours = 60m;

    /// <summary>The most probation months of an offer.</summary>
    public const int MaximumProbationMonths = 12;

    /// <summary>The currencies of an offer.</summary>
    public static readonly string[] Currencies = ["EUR", "CHF"];

    /// <summary>The contract types of an offer.</summary>
    public static readonly string[] ContractTypes = ["permanent", "fixed_term", "apprenticeship", "contractor", "internship"];

    /// <summary>Initializes a new instance of the <see cref="CreateCandidateOfferCommandValidator"/> class.</summary>
    public CreateCandidateOfferCommandValidator()
    {
        this.Check<CreateCandidateOfferCommand>((command, failures) =>
        {
            ContractRules.Amount(failures, "proposed_salary", command.ProposedSalary, Presence.Required, 0m, max: null);
            ContractRules.OneOf(failures, "currency", command.Currency, Presence.Optional, Currencies);
            _ = ContractRules.Filled(failures, "start_date", command.StartDate, Presence.Required);
            ContractRules.OneOf(failures, "employment_type", command.EmploymentType, Presence.Optional, RecruitingEmploymentTypes.All);
            ContractRules.OneOf(failures, "contract_type", command.ContractType, Presence.Optional, ContractTypes);
            if (command.WeeklyHours.Or(fallback: null) is { } hours && (hours < 1m || hours > MaximumWeeklyHours))
            {
                ContractRules.Add(failures, "weekly_hours", "The weekly hours field must be between 1 and 60.");
            }

            TimeRulesValidation.Whole(failures, "probation_months", command.ProbationMonths, Presence.Optional, 0, MaximumProbationMonths);
            _ = ContractRules.Filled(failures, "valid_until", command.ValidUntil, Presence.Optional);
        });
    }
}
