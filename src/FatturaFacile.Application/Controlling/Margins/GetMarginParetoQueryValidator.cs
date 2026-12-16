// <copyright file="GetMarginParetoQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Validates <see cref="GetMarginParetoQuery"/>.</summary>
public sealed class GetMarginParetoQueryValidator : AbstractValidator<GetMarginParetoQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMarginParetoQueryValidator"/> class.</summary>
    public GetMarginParetoQueryValidator()
    {
        this.Check((query, failures) => MarginRules.Check(failures, query.Filter));
    }
}
