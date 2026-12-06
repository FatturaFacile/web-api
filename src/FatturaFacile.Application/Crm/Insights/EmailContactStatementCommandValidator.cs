// <copyright file="EmailContactStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Validates <see cref="EmailContactStatementCommand"/> with the rules of Laravel "StatementRequest".
/// </summary>
public sealed class EmailContactStatementCommandValidator : AbstractValidator<EmailContactStatementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EmailContactStatementCommandValidator"/> class.
    /// </summary>
    public EmailContactStatementCommandValidator()
    {
        _ = RuleFor(c => c.To)
            .EmailAddress()
            .WithMessage("The to field must be a valid email address.")
            .MaximumLength(StatementRules.RecipientMaxLength)
            .WithMessage("The to field must not be greater than 255 characters.")
            .When(c => !string.IsNullOrEmpty(c.To))
            .OverridePropertyName("to");
    }
}
