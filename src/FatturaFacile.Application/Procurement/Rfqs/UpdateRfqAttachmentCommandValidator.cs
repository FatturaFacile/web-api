// <copyright file="UpdateRfqAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="UpdateRfqAttachmentCommand"/>.
/// </summary>
public sealed class UpdateRfqAttachmentCommandValidator : AbstractValidator<UpdateRfqAttachmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRfqAttachmentCommandValidator"/> class.
    /// </summary>
    public UpdateRfqAttachmentCommandValidator()
    {
        _ = RuleFor(c => c.IsVisibleToSuppliers)
            .NotNull()
            .WithMessage("The is visible to suppliers field is required.")
            .OverridePropertyName("is_visible_to_suppliers");
    }
}
