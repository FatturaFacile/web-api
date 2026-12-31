// <copyright file="InvoiceIssuedValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Validates <see cref="InvoiceIssued"/>.</summary>
public sealed class InvoiceIssuedValidator : AbstractValidator<InvoiceIssued>
{
    private const int NumberMaxLength = 100;

    private const int CurrencyLength = 3;

    /// <summary>Initializes a new instance of the <see cref="InvoiceIssuedValidator"/> class.</summary>
    public InvoiceIssuedValidator()
    {
        _ = RuleFor(e => e.InvoiceNumber).NotEmpty().MaximumLength(NumberMaxLength);
        _ = RuleFor(e => e.CustomerId).NotEmpty();
        _ = RuleFor(e => e.Currency).NotNull().Length(CurrencyLength).Must(c => c?.All(char.IsAsciiLetterUpper) == true);
    }
}
