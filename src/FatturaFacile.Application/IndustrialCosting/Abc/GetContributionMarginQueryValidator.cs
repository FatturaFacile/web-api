// <copyright file="GetContributionMarginQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Validates <see cref="GetContributionMarginQuery"/>.</summary>
public sealed class GetContributionMarginQueryValidator : AbstractValidator<GetContributionMarginQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetContributionMarginQueryValidator"/> class.</summary>
    public GetContributionMarginQueryValidator()
    {
        this.Check((query, failures) =>
        {
            CheckDate(failures, "from", query.From);
            CheckDate(failures, "to", query.To);
        });
    }

    private static void CheckDate(ICollection<ValidationFailure> failures, string field, string? value)
    {
        if (!string.IsNullOrEmpty(value) && !DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
        {
            ContractRules.Add(failures, field, $"The {field} field must be a date (yyyy-MM-dd).");
        }
    }
}
