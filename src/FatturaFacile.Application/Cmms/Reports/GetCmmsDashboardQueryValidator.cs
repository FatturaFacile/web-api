// <copyright file="GetCmmsDashboardQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Validates <see cref="GetCmmsDashboardQuery"/>.</summary>
public sealed class GetCmmsDashboardQueryValidator : AbstractValidator<GetCmmsDashboardQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCmmsDashboardQueryValidator"/> class.</summary>
    public GetCmmsDashboardQueryValidator()
    {
        this.Check((query, failures) => CmmsReportRules.Check(failures, query.Scope));
    }
}
