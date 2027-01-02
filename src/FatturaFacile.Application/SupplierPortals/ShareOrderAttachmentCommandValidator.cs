// <copyright file="ShareOrderAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ShareOrderAttachmentCommand"/>.</summary>
public sealed class ShareOrderAttachmentCommandValidator : AbstractValidator<ShareOrderAttachmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ShareOrderAttachmentCommandValidator"/> class.</summary>
    public ShareOrderAttachmentCommandValidator()
    {
        _ = RuleFor(c => c.Input.AttachmentId).NotEmpty();
        _ = RuleFor(c => c.Input.Kind).NotEmpty().Must(v => v is null || OrderCollaborationRules.AttachmentKinds.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(c => c.Input.Title).MaximumLength(255);
    }
}
