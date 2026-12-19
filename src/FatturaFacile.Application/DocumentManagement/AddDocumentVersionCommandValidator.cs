// <copyright file="AddDocumentVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks <see cref="AddDocumentVersionCommand"/>.</summary>
public sealed class AddDocumentVersionCommandValidator : AbstractValidator<AddDocumentVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddDocumentVersionCommandValidator"/> class.</summary>
    public AddDocumentVersionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsUploadRules.Check(command.File, required: true, DmsFileRules.Library, DmsFileRules.MaxKilobytes, context);
            DmsUploadRules.MaxLength(command.Comment, "comment", 500, context);
        });
    }
}
