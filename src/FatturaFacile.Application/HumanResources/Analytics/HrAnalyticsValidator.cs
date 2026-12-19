// <copyright file="HrAnalyticsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Validates the query string shared by the workforce analytics, worded like the Laravel form request.</summary>
/// <typeparam name="TQuery">The analysis.</typeparam>
public abstract class HrAnalyticsValidator<TQuery> : AbstractValidator<TQuery>
    where TQuery : IHrAnalyticsQuery
{
    /// <summary>Initializes a new instance of the <see cref="HrAnalyticsValidator{TQuery}"/> class.</summary>
    protected HrAnalyticsValidator()
    {
        this.Check<TQuery>((query, failures) =>
        {
            var filter = query.Filter;
            if (filter.Granularity is { } granularity && !HrAnalyticsGranularities.All.Contains(granularity, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "granularity", "The selected granularity is invalid.");
            }

            if (filter.Days is < 1 or > HrAnalyticsFilter.MaximumDays)
            {
                ContractRules.Add(failures, "days", $"The days field must be between 1 and {HrAnalyticsFilter.MaximumDays}.");
            }

            if (filter.From is { } from && filter.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
