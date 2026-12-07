// <copyright file="GetReclassifiedStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// Validates <see cref="GetReclassifiedStatementQuery"/>: the scheme and the fiscal year are required (unknown ones answer 404).
/// </summary>
public sealed class GetReclassifiedStatementQueryValidator : YearStatementValidator<GetReclassifiedStatementQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetReclassifiedStatementQueryValidator"/> class.
    /// </summary>
    public GetReclassifiedStatementQueryValidator()
    {
        _ = RuleFor(q => q.SchemeId)
            .NotNull()
            .WithMessage("The scheme id field is required.")
            .OverridePropertyName("scheme_id");
    }
}
