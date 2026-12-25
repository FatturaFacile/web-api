// <copyright file="ExportUniEmensFlowQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="ExportUniEmensFlowQuery"/>.</summary>
public sealed class ExportUniEmensFlowQueryValidator : AbstractValidator<ExportUniEmensFlowQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportUniEmensFlowQueryValidator"/> class.</summary>
    public ExportUniEmensFlowQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => MonthFlowChecks.Check(context, query.Month));
    }
}
