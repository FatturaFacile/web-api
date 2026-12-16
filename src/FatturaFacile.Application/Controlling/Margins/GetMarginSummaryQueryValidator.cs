// <copyright file="GetMarginSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Validates <see cref="GetMarginSummaryQuery"/>.</summary>
public sealed class GetMarginSummaryQueryValidator : AbstractValidator<GetMarginSummaryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetMarginSummaryQueryValidator"/> class.</summary>
    public GetMarginSummaryQueryValidator()
    {
        this.Check((query, failures) => MarginRules.Check(failures, query.Filter));
    }
}
