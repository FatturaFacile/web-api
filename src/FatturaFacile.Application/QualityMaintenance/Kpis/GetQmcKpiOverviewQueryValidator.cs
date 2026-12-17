// <copyright file="GetQmcKpiOverviewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Validates <see cref="GetQmcKpiOverviewQuery"/>.</summary>
public sealed class GetQmcKpiOverviewQueryValidator : AbstractValidator<GetQmcKpiOverviewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetQmcKpiOverviewQueryValidator"/> class.</summary>
    public GetQmcKpiOverviewQueryValidator()
    {
        this.Check(QmcKpiPeriodChecks.Check);
    }
}
