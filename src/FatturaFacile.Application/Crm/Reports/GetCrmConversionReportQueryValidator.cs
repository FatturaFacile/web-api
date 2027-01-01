// <copyright file="GetCrmConversionReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Validates <see cref="GetCrmConversionReportQuery"/>.</summary>
public sealed class GetCrmConversionReportQueryValidator : AbstractValidator<GetCrmConversionReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCrmConversionReportQueryValidator"/> class.</summary>
    public GetCrmConversionReportQueryValidator()
    {
        _ = RuleFor(q => q.To).Must((q, to) => !(to < q.From)).OverridePropertyName("to").WithMessage("The end cannot precede the start.");
    }
}
