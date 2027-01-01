// <copyright file="CreateBankChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="CreateBankChangeCommand"/>.</summary>
public sealed class CreateBankChangeCommandValidator : AbstractValidator<CreateBankChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBankChangeCommandValidator"/> class.</summary>
    public CreateBankChangeCommandValidator()
    {
        _ = RuleFor(c => c.Input.SupplierId).NotEmpty();
        _ = RuleFor(c => c.Input.AccountHolder).NotEmpty().MaximumLength(150);
        _ = RuleFor(c => c.Input.Iban).NotEmpty().MaximumLength(42);
        _ = RuleFor(c => c.Input.Bic).Matches("^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$").When(c => !string.IsNullOrEmpty(c.Input.Bic));
        _ = RuleFor(c => c.Input.BankName).MaximumLength(150);
        _ = RuleFor(c => c.Input.Reason).MaximumLength(2000);
    }
}
