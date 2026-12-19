// <copyright file="CheckInDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CheckInDocumentCommand"/>.</summary>
public sealed class CheckInDocumentCommandValidator : AbstractValidator<CheckInDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckInDocumentCommandValidator"/> class.</summary>
    public CheckInDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsUploadRules.Check(command.File, required: false, DmsFileRules.Library, DmsFileRules.MaxKilobytes, context);
            DmsUploadRules.MaxLength(command.Comment, "comment", 500, context);
        });
    }
}
