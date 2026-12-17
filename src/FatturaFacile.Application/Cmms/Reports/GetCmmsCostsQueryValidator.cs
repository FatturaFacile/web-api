// <copyright file="GetCmmsCostsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Validates <see cref="GetCmmsCostsQuery"/>.</summary>
public sealed class GetCmmsCostsQueryValidator : AbstractValidator<GetCmmsCostsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsCostsQueryValidator"/> class.</summary>
    public GetCmmsCostsQueryValidator()
    {
        this.Check((query, failures) => CmmsReportRules.Check(failures, query.Scope));
    }
}
