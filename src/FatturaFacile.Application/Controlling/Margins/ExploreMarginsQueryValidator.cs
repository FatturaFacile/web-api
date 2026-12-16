// <copyright file="ExploreMarginsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Validates <see cref="ExploreMarginsQuery"/>.</summary>
public sealed class ExploreMarginsQueryValidator : AbstractValidator<ExploreMarginsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExploreMarginsQueryValidator"/> class.</summary>
    public ExploreMarginsQueryValidator()
    {
        this.Check((query, failures) => MarginRules.Check(failures, query.Filter));
    }
}
