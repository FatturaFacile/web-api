// <copyright file="RequestOwnBankChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RequestOwnBankChangeCommand"/>.</summary>
public sealed class RequestOwnBankChangeCommandValidator : AbstractValidator<RequestOwnBankChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RequestOwnBankChangeCommandValidator"/> class.</summary>
    public RequestOwnBankChangeCommandValidator()
    {
        _ = RuleFor(c => c.Input.AccountHolder).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Input.Iban).NotEmpty().MaximumLength(42);
        _ = RuleFor(c => c.Input.Bic).Matches("^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$").When(c => !string.IsNullOrEmpty(c.Input.Bic));
        _ = RuleFor(c => c.Input.BankName).MaximumLength(150);
        _ = RuleFor(c => c.Input.Reason).MaximumLength(2000);
    }
}
