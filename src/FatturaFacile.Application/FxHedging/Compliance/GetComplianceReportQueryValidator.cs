// <copyright file="GetComplianceReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>Validates <see cref="GetComplianceReportQuery"/>.</summary>
public sealed class GetComplianceReportQueryValidator : AbstractValidator<GetComplianceReportQuery>
{
    /// <summary>The first year of a report.</summary>
    public const int MinYear = 2000;

    /// <summary>The last year of a report.</summary>
    public const int MaxYear = 2100;

    /// <summary>Initializes a new instance of the <see cref="GetComplianceReportQueryValidator"/> class.</summary>
    public GetComplianceReportQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (string.IsNullOrWhiteSpace(query.Year))
            {
                return;
            }

            if (!int.TryParse(query.Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
            {
                ContractRules.Add(failures, "year", "The year field must be an integer.");
            }
            else if (year is < MinYear or > MaxYear)
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }
        });
    }
}
