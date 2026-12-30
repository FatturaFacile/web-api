// <copyright file="CreateOaiCashierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="CreateOaiCashierCommand"/>.</summary>
public sealed class CreateOaiCashierCommandValidator : AbstractValidator<CreateOaiCashierCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOaiCashierCommandValidator"/> class.</summary>
    public CreateOaiCashierCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().MaximumLength(255).EmailAddress().OverridePropertyName("email");
        _ = RuleFor(c => c.Name).NotEmpty().MaximumLength(255).OverridePropertyName("name");
        _ = RuleFor(c => c.FiscalId).NotEmpty().MaximumLength(40).OverridePropertyName("fiscal_id");
    }
}
