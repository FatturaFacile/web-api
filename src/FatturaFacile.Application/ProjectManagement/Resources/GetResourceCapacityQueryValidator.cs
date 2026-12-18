// <copyright file="GetResourceCapacityQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>Validates <see cref="GetResourceCapacityQuery"/>.</summary>
public sealed class GetResourceCapacityQueryValidator : AbstractValidator<GetResourceCapacityQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetResourceCapacityQueryValidator"/> class.</summary>
    public GetResourceCapacityQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var from = Day(failures, "from", query.From);
            var to = Day(failures, "to", query.To);
            if (from is { } first && to is { } last)
            {
                if (last < first)
                {
                    ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
                }
                else if (last.DayNumber - first.DayNumber > CapacityLoad.MaxWeeks * 7)
                {
                    ContractRules.Add(failures, "to", "The window can span at most 26 weeks.");
                }
            }
        });
    }

    private static DateOnly? Day(ICollection<FluentValidation.Results.ValidationFailure> failures, string field, string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            ContractRules.Add(failures, field, $"The {field} field is required.");
            return null;
        }

        if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            return day;
        }

        ContractRules.Add(failures, field, $"The {field} field must match the format Y-m-d.");
        return null;
    }
}
