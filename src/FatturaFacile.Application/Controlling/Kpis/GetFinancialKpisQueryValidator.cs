// <copyright file="GetFinancialKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Validates <see cref="GetFinancialKpisQuery"/>.</summary>
public sealed class GetFinancialKpisQueryValidator : AbstractValidator<GetFinancialKpisQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetFinancialKpisQueryValidator"/> class.</summary>
    public GetFinancialKpisQueryValidator()
    {
        this.Check((query, failures) =>
        {
            _ = QueryRules.Date(failures, "as_of", query.AsOf);
            QueryRules.WholeNumber(failures, "months", query.Months, required: false, 1, 36);
        });
    }
}
