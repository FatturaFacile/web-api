// <copyright file="AddChildcareChildDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="AddChildcareChildDocumentCommand"/>.</summary>
public sealed class AddChildcareChildDocumentCommandValidator : AbstractValidator<AddChildcareChildDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddChildcareChildDocumentCommandValidator"/> class.</summary>
    public AddChildcareChildDocumentCommandValidator()
    {
        _ = RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        _ = RuleFor(x => x.Content)
            .Must(content => content is not { } file
                || (file.Length is > 0 and <= ChildcareDocumentFiles.MaximumBytes && ChildcareDocumentFiles.Detect(file.Span) is not null))
            .WithMessage("The file must be a PDF, JPEG or PNG of at most 10 MB.")
            .OverridePropertyName("file");
    }
}
