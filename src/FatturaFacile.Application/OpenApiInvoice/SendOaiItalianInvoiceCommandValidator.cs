// <copyright file="SendOaiItalianInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SendOaiItalianInvoiceCommand"/>.</summary>
public sealed class SendOaiItalianInvoiceCommandValidator : AbstractValidator<SendOaiItalianInvoiceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SendOaiItalianInvoiceCommandValidator"/> class.</summary>
    public SendOaiItalianInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.Xml).NotEmpty().MaximumLength(5_000_000);
        _ = RuleFor(c => c.LocalInvoiceId).MaximumLength(40);
        _ = RuleFor(c => c.SignatureUser).MaximumLength(255).Must(IsHeaderValue).WithMessage("The signature user holds control characters.");
        _ = RuleFor(c => c.SignaturePassword).MaximumLength(255).Must(IsHeaderValue).WithMessage("The signature password holds control characters.");
        _ = RuleFor(c => c.SignatureUser).NotEmpty().When(c => !string.IsNullOrEmpty(c.SignaturePassword));
        _ = RuleFor(c => c.SignaturePassword).NotEmpty().When(c => !string.IsNullOrEmpty(c.SignatureUser));
    }

    private static bool IsHeaderValue(string? value) => value?.Any(char.IsControl) != true;
}
