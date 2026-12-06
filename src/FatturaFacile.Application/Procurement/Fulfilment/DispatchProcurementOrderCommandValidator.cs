// <copyright file="DispatchProcurementOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Validates a dispatch request (Laravel "DispatchPurchaseOrderRequest").
/// </summary>
public sealed class DispatchProcurementOrderCommandValidator : AbstractValidator<DispatchProcurementOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DispatchProcurementOrderCommandValidator"/> class.
    /// </summary>
    public DispatchProcurementOrderCommandValidator()
    {
        _ = RuleFor(c => c.Input.Channel)
            .NotEmpty()
            .WithMessage("The channel field is required.")
            .OverridePropertyName("channel");
        _ = RuleFor(c => c.Input.Channel)
            .Must(PurchaseOrderDispatchChannels.IsValid)
            .WithMessage("The selected channel is invalid.")
            .When(c => !string.IsNullOrEmpty(c.Input.Channel))
            .OverridePropertyName("channel");
        _ = RuleFor(c => c.Input.Recipient)
            .MaximumLength(PurchaseOrderDispatch.RecipientMaxLength)
            .WithMessage("The recipient field must not be greater than 190 characters.")
            .OverridePropertyName("recipient");
    }
}
