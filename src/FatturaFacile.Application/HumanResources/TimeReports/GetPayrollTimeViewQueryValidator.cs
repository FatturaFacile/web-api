// <copyright file="GetPayrollTimeViewQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Validates <see cref="GetPayrollTimeViewQuery"/>.</summary>
public sealed class GetPayrollTimeViewQueryValidator : AbstractValidator<GetPayrollTimeViewQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetPayrollTimeViewQueryValidator"/> class.</summary>
    public GetPayrollTimeViewQueryValidator()
    {
        this.Check<GetPayrollTimeViewQuery>((query, failures) => TimePeriodRules.Check(failures, query.From, query.To, limitToYear: true));
    }
}
