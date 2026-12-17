// <copyright file="GetQmsKpisQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Validates <see cref="GetQmsKpisQuery"/>.</summary>
public sealed class GetQmsKpisQueryValidator : AbstractValidator<GetQmsKpisQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetQmsKpisQueryValidator"/> class.</summary>
    public GetQmsKpisQueryValidator()
    {
        this.Check(QmcKpiPeriodChecks.Check);
    }
}
