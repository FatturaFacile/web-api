// <copyright file="GetCostCenterTreeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Validates <see cref="GetCostCenterTreeQuery"/>.</summary>
public sealed class GetCostCenterTreeQueryValidator : AbstractValidator<GetCostCenterTreeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCostCenterTreeQueryValidator"/> class.</summary>
    public GetCostCenterTreeQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.WholeNumber(failures, "fiscal_year", query.FiscalYear, required: true, 2000, 2100);
            QueryRules.WholeNumber(failures, "from_month", query.FromMonth, required: false, 1, 12);
            QueryRules.WholeNumber(failures, "to_month", query.ToMonth, required: false, 1, 12);
        });
    }
}
