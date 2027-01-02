// <copyright file="CreateSelfBillingRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Validates <see cref="CreateSelfBillingRunCommand"/>.</summary>
public sealed class CreateSelfBillingRunCommandValidator : AbstractValidator<CreateSelfBillingRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSelfBillingRunCommandValidator"/> class.</summary>
    public CreateSelfBillingRunCommandValidator()
    {
        _ = RuleFor(c => c.Input).NotNull().SetValidator(new SelfBillingRunInputValidator());
    }
}
