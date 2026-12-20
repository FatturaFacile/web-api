// <copyright file="CloseWithholdingStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="CloseWithholdingStatementCommand"/>.</summary>
public sealed class CloseWithholdingStatementCommandValidator : AbstractValidator<CloseWithholdingStatementCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseWithholdingStatementCommandValidator"/> class.</summary>
    public CloseWithholdingStatementCommandValidator()
    {
        _ = RuleFor(c => c).Custom((request, context) =>
            WithholdingStatementRules.Check(request.Year, request.PeriodType, request.Period, request.Canton, cantonRequired: true, context));
    }
}
