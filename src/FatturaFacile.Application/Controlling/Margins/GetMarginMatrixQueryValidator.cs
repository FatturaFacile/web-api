// <copyright file="GetMarginMatrixQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Validates <see cref="GetMarginMatrixQuery"/>.</summary>
public sealed class GetMarginMatrixQueryValidator : AbstractValidator<GetMarginMatrixQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMarginMatrixQueryValidator"/> class.</summary>
    public GetMarginMatrixQueryValidator()
    {
        this.Check((query, failures) => MarginRules.Check(failures, query.Filter));
    }
}
