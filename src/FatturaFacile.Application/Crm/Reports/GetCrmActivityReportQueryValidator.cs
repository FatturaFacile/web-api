// <copyright file="GetCrmActivityReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Validates <see cref="GetCrmActivityReportQuery"/>.</summary>
public sealed class GetCrmActivityReportQueryValidator : AbstractValidator<GetCrmActivityReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCrmActivityReportQueryValidator"/> class.</summary>
    public GetCrmActivityReportQueryValidator()
    {
        _ = RuleFor(q => q.To).Must((q, to) => !(to < q.From)).OverridePropertyName("to").WithMessage("The end cannot precede the start.");
    }
}
