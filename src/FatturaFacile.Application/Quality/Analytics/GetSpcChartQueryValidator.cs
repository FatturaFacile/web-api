// <copyright file="GetSpcChartQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>Validates <see cref="GetSpcChartQuery"/>.</summary>
public sealed class GetSpcChartQueryValidator : AbstractValidator<GetSpcChartQuery>
{
    private const int MaxLimit = 500;

    /// <summary>Initializes a new instance of the <see cref="GetSpcChartQueryValidator"/> class.</summary>
    public GetSpcChartQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.ParameterId is null)
            {
                ContractRules.Add(failures, "parameter_id", "The parameter id field is required.");
            }

            AnalyticsRules.Readable(failures, "parameter_id", query.ParameterId, AnalyticsRules.Id(query.ParameterId) is not null, "UUID");
            AnalyticsRules.Readable(failures, "product_id", query.ProductId, AnalyticsRules.Id(query.ProductId) is not null, "UUID");
            AnalyticsRules.Period(failures, query.From, query.To);
            var limit = int.TryParse(query.Limit, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number is >= 1 and <= MaxLimit;
            AnalyticsRules.Readable(failures, "limit", query.Limit, limit, "number between 1 and 500");
        });
    }
}
