// <copyright file="UpdateOaiCashRegisterCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="UpdateOaiCashRegisterCommand"/>.</summary>
public sealed class UpdateOaiCashRegisterCommandValidator : AbstractValidator<UpdateOaiCashRegisterCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOaiCashRegisterCommandValidator"/> class.</summary>
    public UpdateOaiCashRegisterCommandValidator()
    {
        _ = RuleFor(c => c.StoreId).NotEmpty().MaximumLength(80).OverridePropertyName("store_id");
        _ = RuleFor(c => c.CashRegisterId).NotEmpty().MaximumLength(80).OverridePropertyName("cash_register_id");
        _ = RuleFor(c => c.Label).NotEmpty().MaximumLength(120).OverridePropertyName("label");
    }
}
