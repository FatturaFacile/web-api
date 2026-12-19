// <copyright file="ExtendCandidateConsentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="ExtendCandidateConsentCommand"/>.</summary>
public sealed class ExtendCandidateConsentCommandValidator : AbstractValidator<ExtendCandidateConsentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ExtendCandidateConsentCommandValidator"/> class.</summary>
    public ExtendCandidateConsentCommandValidator()
    {
        this.Check<ExtendCandidateConsentCommand>((command, failures) =>
        {
            if (ContractRules.Filled(failures, "months", command.Months, Presence.Required) && !UpdateRecruitingConfigurationCommandValidator.AllowedRetentionMonths.Contains(command.Months.Value!.Value))
            {
                ContractRules.Add(failures, "months", "The selected months is invalid.");
            }
        });
    }
}
