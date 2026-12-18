// <copyright file="GetTimeReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Validates <see cref="GetTimeReportQuery"/>.</summary>
public sealed class GetTimeReportQueryValidator : AbstractValidator<GetTimeReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTimeReportQueryValidator"/> class.</summary>
    public GetTimeReportQueryValidator()
    {
        this.Check<GetTimeReportQuery>((query, failures) => TimePeriodRules.Check(failures, query.From, query.To, limitToYear: true));
    }
}
