// <copyright file="SendCustomerStatementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Validates the delivery of a statement.
/// </summary>
public sealed class SendCustomerStatementCommandValidator : AbstractValidator<SendCustomerStatementCommand>
{
    /// <summary>
    /// The longest recipient.
    /// </summary>
    public const int RecipientMaxLength = 255;

    private static readonly string[] Locales = ["it", "de", "fr", "en"];

    /// <summary>
    /// Initializes a new instance of the <see cref="SendCustomerStatementCommandValidator"/> class.
    /// </summary>
    public SendCustomerStatementCommandValidator()
    {
        _ = RuleFor(c => c.From.Value)
            .NotNull()
            .WithMessage("The from field is required.")
            .OverridePropertyName("from");
        _ = RuleFor(c => c.To.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The to field is required.")
            .Must((c, to) => c.From.Value is not { } from || to >= from)
            .WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
        _ = RuleFor(c => c.Recipient.Value)
            .EmailAddress()
            .WithMessage("The recipient field must be a valid email address.")
            .MaximumLength(RecipientMaxLength)
            .WithMessage("The recipient field must not be greater than 255 characters.")
            .When(c => !string.IsNullOrEmpty(c.Recipient.Value))
            .OverridePropertyName("recipient");
        _ = RuleFor(c => c.Locale.Value)
            .Must(locale => Locales.Contains(locale, StringComparer.Ordinal))
            .WithMessage("The selected locale is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Locale.Value))
            .OverridePropertyName("locale");
    }
}
