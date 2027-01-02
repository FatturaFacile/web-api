// <copyright file="CreateOwnAsnCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="CreateOwnAsnCommand"/>.
/// </summary>
public sealed class CreateOwnAsnCommandValidator : AbstractValidator<CreateOwnAsnCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateOwnAsnCommandValidator"/> class.</summary>
    public CreateOwnAsnCommandValidator()
    {
        _ = RuleFor(c => c.Input.PurchaseOrderId).NotEmpty();
        _ = RuleFor(c => c.Input).SetValidator(new AsnInputValidator());
    }
}
