// <copyright file="GetCrmPipelineReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Validates <see cref="GetCrmPipelineReportQuery"/>.</summary>
public sealed class GetCrmPipelineReportQueryValidator : AbstractValidator<GetCrmPipelineReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetCrmPipelineReportQueryValidator"/> class.</summary>
    public GetCrmPipelineReportQueryValidator()
    {
        _ = RuleFor(q => q.To).Must((q, to) => !(to < q.From)).OverridePropertyName("to").WithMessage("The end cannot precede the start.");
    }
}
