// <copyright file="ParseSupplierTermClauseQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the clause to read: required, up to 255 characters (Laravel "ParseClauseRequest").
/// </summary>
public sealed class ParseSupplierTermClauseQueryValidator : AbstractValidator<ParseSupplierTermClauseQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ParseSupplierTermClauseQueryValidator"/> class.
    /// </summary>
    public ParseSupplierTermClauseQueryValidator()
    {
        _ = RuleFor(q => q.Clause.Value)
            .NotEmpty()
            .WithMessage("The clause field is required.")
            .OverridePropertyName("clause");
        _ = RuleFor(q => q.Clause.Value)
            .MaximumLength(PayableRuleLimits.ClauseMaxLength)
            .WithMessage("The clause field must not be greater than 255 characters.")
            .OverridePropertyName("clause");
    }
}
