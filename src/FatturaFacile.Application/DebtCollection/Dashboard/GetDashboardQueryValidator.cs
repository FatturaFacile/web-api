// <copyright file="GetDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Dashboard;

/// <summary>Validates <see cref="GetDashboardQuery"/>.</summary>
public sealed class GetDashboardQueryValidator : AbstractValidator<GetDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetDashboardQueryValidator"/> class.</summary>
    public GetDashboardQueryValidator()
    {
        this.Check((query, failures) => DebtFilterRules.Day(failures, "as_of", query.AsOf));
    }
}
