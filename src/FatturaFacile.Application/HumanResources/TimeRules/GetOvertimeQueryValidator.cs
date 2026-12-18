// <copyright file="GetOvertimeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeReports;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="GetOvertimeQuery"/>.</summary>
public sealed class GetOvertimeQueryValidator : AbstractValidator<GetOvertimeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetOvertimeQueryValidator"/> class.</summary>
    public GetOvertimeQueryValidator()
    {
        this.Check<GetOvertimeQuery>((query, failures) => TimePeriodRules.Check(failures, query.From, query.To, limitToYear: true));
    }
}
