// <copyright file="ExportMarginsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Validates <see cref="ExportMarginsQuery"/>.</summary>
public sealed class ExportMarginsQueryValidator : AbstractValidator<ExportMarginsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportMarginsQueryValidator"/> class.</summary>
    public ExportMarginsQueryValidator()
    {
        this.Check((query, failures) => MarginRules.Check(failures, query.Filter));
    }
}
