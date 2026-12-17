// <copyright file="GetCmmsKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Validates <see cref="GetCmmsKpisQuery"/>.</summary>
public sealed class GetCmmsKpisQueryValidator : AbstractValidator<GetCmmsKpisQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsKpisQueryValidator"/> class.</summary>
    public GetCmmsKpisQueryValidator()
    {
        this.Check(QmcKpiPeriodChecks.Check);
    }
}
