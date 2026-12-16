// <copyright file="GetCashPoolTreeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Validates <see cref="GetCashPoolTreeQuery"/>: the day must be a date.</summary>
public sealed class GetCashPoolTreeQueryValidator : AbstractValidator<GetCashPoolTreeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCashPoolTreeQueryValidator"/> class.</summary>
    public GetCashPoolTreeQueryValidator()
    {
        this.Check((query, failures) => FxQueryValues.CheckPeriod(failures, query.AsOf, horizon: null));
    }
}
