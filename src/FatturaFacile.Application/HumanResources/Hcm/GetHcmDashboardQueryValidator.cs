// <copyright file="GetHcmDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>Validates <see cref="GetHcmDashboardQuery"/>.</summary>
public sealed class GetHcmDashboardQueryValidator : AbstractValidator<GetHcmDashboardQuery>
{
    /// <summary>The most days of the window of expiries.</summary>
    public const int MaximumDays = 365;

    /// <summary>Initializes a new instance of the <see cref="GetHcmDashboardQueryValidator"/> class.</summary>
    public GetHcmDashboardQueryValidator()
    {
        this.Check<GetHcmDashboardQuery>((query, failures) =>
        {
            if (query.Days is < 1 or > MaximumDays)
            {
                ContractRules.Add(failures, "days", $"The days field must be between 1 and {MaximumDays}.");
            }

            if ((query.Year is null) != (query.Month is null))
            {
                ContractRules.Add(failures, query.Year is null ? "year" : "month", $"The {(query.Year is null ? "year" : "month")} field is required when {(query.Year is null ? "month" : "year")} is present.");
            }

            if (query.Year is { } year && (year is < TimeRulesValidation.MinimumYear or > TimeRulesValidation.MaximumYear))
            {
                ContractRules.Add(failures, "year", $"The year field must be between {TimeRulesValidation.MinimumYear} and {TimeRulesValidation.MaximumYear}.");
            }

            if (query.Month is < 1 or > 12)
            {
                ContractRules.Add(failures, "month", "The month field must be between 1 and 12.");
            }
        });
    }
}
