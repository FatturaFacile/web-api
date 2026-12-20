// <copyright file="GetWithholdingStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="GetWithholdingStatementQuery"/>.</summary>
public sealed class GetWithholdingStatementQueryValidator : AbstractValidator<GetWithholdingStatementQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetWithholdingStatementQueryValidator"/> class.</summary>
    public GetWithholdingStatementQueryValidator()
    {
        _ = RuleFor(c => c).Custom((request, context) =>
            WithholdingStatementRules.Check(request.Year, request.PeriodType, request.Period, request.Canton, cantonRequired: false, context));
    }
}
