// <copyright file="GetContactStatementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Validates <see cref="GetContactStatementQuery"/> with the rules of Laravel "StatementRequest" ("to" must be an e-mail
/// address of at most 255 characters).
/// </summary>
public sealed class GetContactStatementQueryValidator : AbstractValidator<GetContactStatementQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetContactStatementQueryValidator"/> class.
    /// </summary>
    public GetContactStatementQueryValidator()
    {
        _ = RuleFor(q => q.To)
            .EmailAddress()
            .WithMessage("The to field must be a valid email address.")
            .MaximumLength(StatementRules.RecipientMaxLength)
            .WithMessage("The to field must not be greater than 255 characters.")
            .When(q => !string.IsNullOrEmpty(q.To))
            .OverridePropertyName("to");
    }
}
