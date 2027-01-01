// <copyright file="UploadOrderAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="UploadOrderAttachmentCommand"/>.</summary>
public sealed class UploadOrderAttachmentCommandValidator : AbstractValidator<UploadOrderAttachmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UploadOrderAttachmentCommandValidator"/> class.</summary>
    public UploadOrderAttachmentCommandValidator()
    {
        _ = RuleFor(c => c.Kind).NotEmpty().Must(v => v is null || OrderCollaborationRules.AttachmentKinds.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(c => c.Title).MaximumLength(255);
        _ = RuleFor(c => c.FileName)
            .NotEmpty()
            .Must(v => v is null || OrderCollaborationRules.AttachmentExtensions.Contains(Path.GetExtension(v), StringComparer.OrdinalIgnoreCase));
        _ = RuleFor(c => c.Content)
            .Must(content => content.Length is > 0 and <= (int)OrderCollaborationRules.MaxAttachmentBytes)
            .OverridePropertyName("file");
    }
}
