// <copyright file="GetCopqAnalyticsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Analytics;

/// <summary>Validates <see cref="GetCopqAnalyticsQuery"/>.</summary>
public sealed class GetCopqAnalyticsQueryValidator : AbstractValidator<GetCopqAnalyticsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCopqAnalyticsQueryValidator"/> class.</summary>
    public GetCopqAnalyticsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            AnalyticsRules.Period(failures, query.From, query.To);
            AnalyticsRules.Readable(failures, "product_id", query.ProductId, AnalyticsRules.Id(query.ProductId) is not null, "UUID");
            AnalyticsRules.Readable(failures, "supplier_id", query.SupplierId, AnalyticsRules.Id(query.SupplierId) is not null, "UUID");
        });
    }
}
