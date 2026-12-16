// <copyright file="GetVarianceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Validates <see cref="GetVarianceQuery"/>.</summary>
public sealed class GetVarianceQueryValidator : AbstractValidator<GetVarianceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetVarianceQueryValidator"/> class.</summary>
    /// <param name="plans">The plans.</param>
    public GetVarianceQueryValidator(IRepository<ControllingBudgetPlan> plans)
    {
        this.Check((query, failures) => VarianceRules.Check(failures, query.Filter));
        this.CheckLookups((query, failures, cancellationToken) => VarianceRules.CheckPlansAsync(failures, query.Filter, plans, cancellationToken));
    }
}
