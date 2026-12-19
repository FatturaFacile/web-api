// <copyright file="RestoreDocumentVersionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="RestoreDocumentVersionCommand"/>.</summary>
public sealed class RestoreDocumentVersionCommandValidator : AbstractValidator<RestoreDocumentVersionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RestoreDocumentVersionCommandValidator"/> class.</summary>
    public RestoreDocumentVersionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => DmsUploadRules.MaxLength(command.Comment, "comment", 500, context));
    }
}
