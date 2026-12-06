// <copyright file="StoreRfqAttachmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Validates <see cref="StoreRfqAttachmentCommand"/>.
/// </summary>
public sealed class StoreRfqAttachmentCommandValidator : AbstractValidator<StoreRfqAttachmentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StoreRfqAttachmentCommandValidator"/> class.
    /// </summary>
    public StoreRfqAttachmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.File is null)
            {
                context.AddFailure("file", "The file field is required.");
            }

            RfqUploadRules.Check(context, "file", command.File, RfqUploadRules.AttachmentExtensions);
        });
    }
}
