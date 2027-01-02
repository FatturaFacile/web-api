// <copyright file="UpdateOwnAsnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="UpdateOwnAsnCommand"/>.
/// </summary>
public sealed class UpdateOwnAsnCommandValidator : AbstractValidator<UpdateOwnAsnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateOwnAsnCommandValidator"/> class.</summary>
    public UpdateOwnAsnCommandValidator()
    {
        _ = RuleFor(c => c.Input.PurchaseOrderId).Null();
        _ = RuleFor(c => c.Input).SetValidator(new AsnInputValidator());
    }
}
