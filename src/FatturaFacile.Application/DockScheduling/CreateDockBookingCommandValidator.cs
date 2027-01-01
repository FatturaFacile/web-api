// <copyright file="CreateDockBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="CreateDockBookingCommand"/>.</summary>
public sealed class CreateDockBookingCommandValidator : AbstractValidator<CreateDockBookingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDockBookingCommandValidator"/> class.</summary>
    public CreateDockBookingCommandValidator()
    {
        _ = RuleFor(c => c.Input.ReferenceType).NotEmpty().When(c => c.PurchaseOrderId == null).OverridePropertyName("reference_type");
        _ = RuleFor(c => c.Input.PalletCount).NotNull().OverridePropertyName("pallet_count");
        _ = RuleFor(c => c.Input).SetValidator(new DockBookingInputValidator()).OverridePropertyName("appointment");
    }
}
