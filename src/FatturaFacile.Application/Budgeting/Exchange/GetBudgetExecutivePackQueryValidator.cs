// <copyright file="GetBudgetExecutivePackQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Validates the executive pack.</summary>
public sealed class GetBudgetExecutivePackQueryValidator : AbstractValidator<GetBudgetExecutivePackQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBudgetExecutivePackQueryValidator"/> class.</summary>
    public GetBudgetExecutivePackQueryValidator()
    {
        this.Check((query, failures) => QueryRules.WholeNumber(failures, "through_period", query.ThroughPeriod, required: false, 1, 12));
    }
}
